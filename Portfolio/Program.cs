using Microsoft.AspNetCore.Mvc;
using Portfolio.Data;
using Portfolio.Helpers;
using QuestPDF.Infrastructure;
using Serilog;

// A bootstrap logger captures failures that happen before configuration is read —
// without it, a bad connection string would fail silently at start-up.
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting the portfolio application.");

    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .Enrich.WithMachineName());

    // QuestPDF is free under the Community licence for individuals and small
    // businesses. See https://www.questpdf.com/license.html.
    QuestPDF.Settings.License = LicenseType.Community;

    builder.Services.AddPersistence(builder.Configuration);
    builder.Services.AddIdentityConfiguration();
    builder.Services.AddApplicationServices();
    builder.Services.AddSingleton<Portfolio.Traffic>();
    builder.Services.AddSingleton<Portfolio.VisitStore>();
    builder.Services.AddHttpClient("festivals", client => client.Timeout = TimeSpan.FromSeconds(6));

    builder.Services.AddControllersWithViews(options =>
    {
        // Every non-GET request must carry a valid antiforgery token, including any
        // added later that forgets the attribute.
        options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    });

    builder.Services.AddRouting(options => options.LowercaseUrls = true);

    builder.Services.AddAntiforgery(options =>
    {
        options.Cookie.Name = "Portfolio.Antiforgery";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    });

    builder.Services.AddResponseCompression(options => options.EnableForHttps = true);

    var app = builder.Build();

    if (app.Environment.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();
    }
    else
    {
        app.UseExceptionHandler("/error");
        app.UseHsts();
    }

    // Renders friendly pages for 404s and other status-only responses.
    app.UseStatusCodePagesWithReExecute("/error/{0}");

    app.UseHttpsRedirection();
    app.UseResponseCompression();

    app.UseSerilogRequestLogging(options =>
    {
        options.MessageTemplate =
            "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";
    });

    // Uploaded resumes are only served through the controller, which checks the
    // visibility setting. Older uploaded SVGs remain displayable as images but
    // are sandboxed if opened as a document.
    app.UseWhen(context => !UploadPathHelper.IsPrivateDocument(context.Request.Path.Value), branch =>
        branch.UseStaticFiles(new StaticFileOptions
        {
            OnPrepareResponse = context =>
            {
                context.Context.Response.Headers["X-Content-Type-Options"] = "nosniff";
                if (context.File.Name.EndsWith(".svg", StringComparison.OrdinalIgnoreCase))
                {
                    context.Context.Response.Headers["Content-Security-Policy"] = "sandbox; default-src 'none'; style-src 'unsafe-inline'";
                }
            }
        }));
    app.UseRouting();

    app.UseAuthentication();
    app.UseAuthorization();
    app.UseMiddleware<Portfolio.TrafficMiddleware>();

    app.MapControllerRoute(
        name: "areas",
        pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");

    // Applies migrations and seeds roles, the owner account and demo content.
    await DbSeeder.SeedAsync(app.Services);

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "The application terminated unexpectedly.");
    throw;
}
finally
{
    Log.CloseAndFlush();
}

/// <summary>Exposed so integration tests can reference the entry-point assembly.</summary>
public partial class Program;
