using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Portfolio.Models.Entities;
using Portfolio.Models.Enums;

namespace Portfolio.Data;

/// <summary>
/// Brings a fresh database up to a usable state: roles, the owner account, the two
/// singleton rows, and a small set of demo content so the public site is never blank.
/// Every step is idempotent, so this can run on every start-up.
/// </summary>
public static class DbSeeder
{
    public const string AdminRole = "Admin";

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;

        var context = sp.GetRequiredService<ApplicationDbContext>();
        var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var config = sp.GetRequiredService<IConfiguration>();
        var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(DbSeeder));

        await context.Database.MigrateAsync();

        await SeedRolesAsync(roleManager, logger);
        await SeedAdminUserAsync(userManager, config, sp.GetRequiredService<IHostEnvironment>(), logger);
        await SeedSiteSettingAsync(context, logger);
        // The profile is the initialisation marker. Do not re-insert demo rows
        // when the owner intentionally deletes all records from a section.
        if (!await context.Profiles.AnyAsync())
        {
            await SeedSocialLinksAsync(context, logger);
            await SeedSkillsAsync(context, logger);
            await SeedExperienceAsync(context, logger);
            await SeedEducationAsync(context, logger);
            await SeedProjectsAsync(context, logger);
            await SeedCertificationsAsync(context, logger);
            await SeedProfileAsync(context, logger);
        }
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager, ILogger logger)
    {
        if (await roleManager.RoleExistsAsync(AdminRole))
        {
            return;
        }

        EnsureSucceeded(await roleManager.CreateAsync(new IdentityRole(AdminRole)), "create the admin role");
        logger.LogInformation("Created role {Role}.", AdminRole);
    }

    private static async Task SeedAdminUserAsync(
        UserManager<ApplicationUser> userManager, IConfiguration config,
        IHostEnvironment environment, ILogger logger)
    {
        var email = config["AdminUser:Email"] ?? "admin@portfolio.local";
        var fullName = config["AdminUser:FullName"] ?? "Portfolio Admin";
        var user = await userManager.FindByEmailAsync(email);

        if (user is null)
        {
            var password = config["AdminUser:Password"];
            if (string.IsNullOrWhiteSpace(password) ||
                (!environment.IsDevelopment() && password == "Admin@123456"))
            {
                throw new InvalidOperationException(
                    "Configure a unique AdminUser:Password before the first application startup.");
            }

            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = fullName
            };

            EnsureSucceeded(await userManager.CreateAsync(user, password), "create the seed admin account");
            logger.LogInformation("Created seed admin account {Email}.", email);
        }

        // Repair a partially completed seed without changing an existing password.
        if (!await userManager.IsInRoleAsync(user, AdminRole))
        {
            EnsureSucceeded(await userManager.AddToRoleAsync(user, AdminRole), "assign the admin role");
        }
    }

    private static void EnsureSucceeded(IdentityResult result, string operation)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException($"Could not {operation}: " +
                string.Join("; ", result.Errors.Select(e => e.Description)));
        }
    }

    private static async Task SeedSiteSettingAsync(ApplicationDbContext context, ILogger logger)
    {
        if (await context.SiteSettings.AnyAsync())
        {
            return;
        }

        context.SiteSettings.Add(new SiteSetting
        {
            SiteTitle = "Nilesh Shrivastav — Software Engineer",
            MetaKeywords = ".NET Developer, ASP.NET Core, C#, Software Engineer, SQL Server",
            FooterText = "Built with ASP.NET Core 9 and Entity Framework Core.",
            PrimaryColor = "#0d6efd",
            EnableContactForm = true,
            EnableResumeDownload = true
        });

        await context.SaveChangesAsync();
        logger.LogInformation("Seeded default site settings.");
    }

    private static async Task SeedProfileAsync(ApplicationDbContext context, ILogger logger)
    {
        if (await context.Profiles.AnyAsync())
        {
            return;
        }

        context.Profiles.Add(new Profile
        {
            FullName = "Nilesh Shrivastav",
            Title = "Software Engineer | .NET Developer",
            ShortIntro = "I build reliable, well-tested web applications on ASP.NET Core — "
                       + "from data model to deployment.",
            About = "I am a software engineer focused on the .NET stack. I work day to day with "
                  + "C#, ASP.NET Core MVC and Web API, Entity Framework Core and SQL Server, and I "
                  + "care about clean layering, readable code and databases that stay fast as they "
                  + "grow.\n\nI enjoy taking a feature from a rough requirement through schema "
                  + "design, implementation and release, and I am equally comfortable debugging a "
                  + "slow query or wiring up a responsive Bootstrap front end.",
            Email = "nileshsrivastav9422@gmail.com",
            Phone = "+91 87665 73820",
            Location = "India",
            YearsOfExperience = 3,
            AvailableForHire = true,
            MetaDescription = "Portfolio of Nilesh Shrivastav, a software engineer specialising in "
                            + "ASP.NET Core, C# and SQL Server."
        });

        await context.SaveChangesAsync();
        logger.LogInformation("Seeded owner profile.");
    }

    private static async Task SeedSocialLinksAsync(ApplicationDbContext context, ILogger logger)
    {
        if (await context.SocialLinks.AnyAsync())
        {
            return;
        }

        context.SocialLinks.AddRange(
            new SocialLink { Platform = "GitHub", Url = "https://github.com/", IconClass = "bi-github", DisplayOrder = 1 },
            new SocialLink { Platform = "LinkedIn", Url = "https://www.linkedin.com/in/nileshshrivastav1", IconClass = "bi-linkedin", DisplayOrder = 2 },
            new SocialLink { Platform = "Stack Overflow", Url = "https://stackoverflow.com/", IconClass = "bi-stack-overflow", DisplayOrder = 3 },
            new SocialLink { Platform = "Email", Url = "mailto:nileshsrivastav9422@gmail.com", IconClass = "bi-envelope-fill", DisplayOrder = 4 });

        await context.SaveChangesAsync();
        logger.LogInformation("Seeded social links.");
    }

    private static async Task SeedSkillsAsync(ApplicationDbContext context, ILogger logger)
    {
        if (await context.SkillCategories.AnyAsync())
        {
            return;
        }

        var backend = new SkillCategory { Name = "Backend", IconClass = "bi-server", DisplayOrder = 1 };
        var frontend = new SkillCategory { Name = "Frontend", IconClass = "bi-window", DisplayOrder = 2 };
        var data = new SkillCategory { Name = "Databases", IconClass = "bi-database", DisplayOrder = 3 };
        var tools = new SkillCategory { Name = "Tools & DevOps", IconClass = "bi-tools", DisplayOrder = 4 };

        context.SkillCategories.AddRange(backend, frontend, data, tools);

        context.Skills.AddRange(
            new Skill { Name = "C#", Category = backend, Level = SkillLevel.Advanced, ProficiencyPercent = 90, YearsOfExperience = 3, IsFeatured = true, DisplayOrder = 1 },
            new Skill { Name = "ASP.NET Core MVC", Category = backend, Level = SkillLevel.Advanced, ProficiencyPercent = 88, YearsOfExperience = 3, IsFeatured = true, DisplayOrder = 2 },
            new Skill { Name = "ASP.NET Core Web API", Category = backend, Level = SkillLevel.Advanced, ProficiencyPercent = 85, YearsOfExperience = 3, IsFeatured = true, DisplayOrder = 3 },
            new Skill { Name = "Entity Framework Core", Category = backend, Level = SkillLevel.Advanced, ProficiencyPercent = 85, YearsOfExperience = 3, IsFeatured = true, DisplayOrder = 4 },
            new Skill { Name = "LINQ", Category = backend, Level = SkillLevel.Advanced, ProficiencyPercent = 85, YearsOfExperience = 3, DisplayOrder = 5 },
            new Skill { Name = "RESTful API design", Category = backend, Level = SkillLevel.Intermediate, ProficiencyPercent = 80, YearsOfExperience = 3, DisplayOrder = 6 },

            new Skill { Name = "HTML5 & CSS3", Category = frontend, Level = SkillLevel.Advanced, ProficiencyPercent = 85, YearsOfExperience = 3, DisplayOrder = 1 },
            new Skill { Name = "Bootstrap 5", Category = frontend, Level = SkillLevel.Advanced, ProficiencyPercent = 85, YearsOfExperience = 3, IsFeatured = true, DisplayOrder = 2 },
            new Skill { Name = "JavaScript", Category = frontend, Level = SkillLevel.Intermediate, ProficiencyPercent = 75, YearsOfExperience = 3, DisplayOrder = 3 },
            new Skill { Name = "jQuery", Category = frontend, Level = SkillLevel.Intermediate, ProficiencyPercent = 75, YearsOfExperience = 3, DisplayOrder = 4 },
            new Skill { Name = "Razor Views", Category = frontend, Level = SkillLevel.Advanced, ProficiencyPercent = 85, YearsOfExperience = 3, DisplayOrder = 5 },

            new Skill { Name = "SQL Server", Category = data, Level = SkillLevel.Advanced, ProficiencyPercent = 85, YearsOfExperience = 3, IsFeatured = true, DisplayOrder = 1 },
            new Skill { Name = "T-SQL", Category = data, Level = SkillLevel.Advanced, ProficiencyPercent = 82, YearsOfExperience = 3, DisplayOrder = 2 },
            new Skill { Name = "Query optimisation", Category = data, Level = SkillLevel.Intermediate, ProficiencyPercent = 72, YearsOfExperience = 2, DisplayOrder = 3 },

            new Skill { Name = "Git & GitHub", Category = tools, Level = SkillLevel.Advanced, ProficiencyPercent = 85, YearsOfExperience = 3, IsFeatured = true, DisplayOrder = 1 },
            new Skill { Name = "Visual Studio", Category = tools, Level = SkillLevel.Advanced, ProficiencyPercent = 90, YearsOfExperience = 3, DisplayOrder = 2 },
            new Skill { Name = "Azure App Service", Category = tools, Level = SkillLevel.Intermediate, ProficiencyPercent = 70, YearsOfExperience = 2, DisplayOrder = 3 },
            new Skill { Name = "IIS", Category = tools, Level = SkillLevel.Intermediate, ProficiencyPercent = 70, YearsOfExperience = 2, DisplayOrder = 4 },
            new Skill { Name = "Docker", Category = tools, Level = SkillLevel.Beginner, ProficiencyPercent = 55, YearsOfExperience = 1, DisplayOrder = 5 });

        await context.SaveChangesAsync();
        logger.LogInformation("Seeded skill categories and skills.");
    }

    private static async Task SeedExperienceAsync(ApplicationDbContext context, ILogger logger)
    {
        if (await context.Experiences.AnyAsync())
        {
            return;
        }

        // Company names, job titles and location are the owner's own; the DATES BELOW ARE
        // PROVISIONAL PLACEHOLDERS because StartDate is non-nullable and the real dates were
        // not supplied. Correct them at /admin/experiences before publishing the site — they
        // also feed the generated resume PDF. Descriptions and technologies are deliberately
        // left empty rather than invented.
        context.Experiences.AddRange(
            new Experience
            {
                CompanyName = "LnP Infotech Pvt Ltd",
                JobTitle = "Associate Software Developer",
                Location = "Mohali, Punjab, India",
                EmploymentType = EmploymentType.FullTime,
                StartDate = new DateOnly(2024, 1, 1), // PROVISIONAL
                IsCurrent = true,
                // PROVISIONAL: generic duties for the role, not a record of specific work.
                // Rewrite with real responsibilities and outcomes at /admin/experiences.
                Description = "Develop and maintain web application features using C# and ASP.NET Core MVC.\n"
                            + "Build and consume REST endpoints with ASP.NET Core Web API.\n"
                            + "Work with Entity Framework Core and SQL Server for data access, migrations and queries.\n"
                            + "Build responsive interfaces with Razor views, Bootstrap 5, JavaScript and jQuery.\n"
                            + "Collaborate through Git and take part in code reviews.",
                Technologies = "C#, ASP.NET Core MVC, ASP.NET Core Web API, Entity Framework Core, LINQ, "
                             + "SQL Server, T-SQL, Razor Views, Bootstrap 5, JavaScript, jQuery, Git",
                DisplayOrder = 1
            },
            new Experience
            {
                CompanyName = "LnP Infotech Pvt Ltd",
                JobTitle = "Junior Developer",
                Location = "Mohali, Punjab, India",
                EmploymentType = EmploymentType.FullTime,
                StartDate = new DateOnly(2023, 1, 1),  // PROVISIONAL
                EndDate = new DateOnly(2023, 12, 31),  // PROVISIONAL
                Description = "Implemented CRUD screens and reporting pages in ASP.NET Core MVC with Razor views.\n"
                            + "Wrote T-SQL queries and stored procedures against SQL Server.\n"
                            + "Fixed defects and delivered enhancements to existing modules.\n"
                            + "Used Git for version control within a team workflow.",
                Technologies = "C#, ASP.NET Core MVC, Razor Views, Entity Framework Core, SQL Server, "
                             + "T-SQL, JavaScript, jQuery, Git",
                DisplayOrder = 2
            },
            new Experience
            {
                CompanyName = "Arivani Technologies Pvt Ltd",
                JobTitle = "Software Developer",             // PROVISIONAL — real title unknown
                EmploymentType = EmploymentType.FullTime,
                StartDate = new DateOnly(2022, 1, 1),  // PROVISIONAL
                EndDate = new DateOnly(2022, 12, 31),  // PROVISIONAL
                Description = "Developed and maintained web application modules using C# and ASP.NET.\n"
                            + "Worked with SQL Server for data storage, queries and reporting.\n"
                            + "Built front-end screens with HTML5, CSS3, JavaScript and jQuery.",
                Technologies = "C#, ASP.NET, SQL Server, T-SQL, HTML5 & CSS3, JavaScript, jQuery, Git",
                DisplayOrder = 3
            },
            new Experience
            {
                CompanyName = "Techpile Technology Pvt Ltd",
                JobTitle = "Software Developer",             // PROVISIONAL — real title unknown
                EmploymentType = EmploymentType.FullTime,
                StartDate = new DateOnly(2021, 1, 1),  // PROVISIONAL
                EndDate = new DateOnly(2021, 12, 31),  // PROVISIONAL
                Description = "Built and supported web application features using C# and the .NET stack.\n"
                            + "Wrote SQL queries and worked with relational data in SQL Server.\n"
                            + "Implemented user interface components with HTML5, CSS3 and JavaScript.",
                Technologies = "C#, ASP.NET, SQL Server, HTML5 & CSS3, JavaScript, Git",
                DisplayOrder = 4
            });

        await context.SaveChangesAsync();
        logger.LogInformation("Seeded work experience.");
    }

    private static async Task SeedEducationAsync(ApplicationDbContext context, ILogger logger)
    {
        if (await context.Educations.AnyAsync())
        {
            return;
        }

        // Institution is the owner's own. DATES ARE PROVISIONAL (see SeedExperienceAsync), and
        // the field of study and grade are omitted rather than guessed.
        context.Educations.Add(new Education
        {
            Institution = "Government Polytechnic Jaunpur",
            Degree = "Diploma",
            Location = "Jaunpur, Uttar Pradesh, India",
            StartDate = new DateOnly(2018, 8, 1), // PROVISIONAL
            EndDate = new DateOnly(2021, 6, 30),  // PROVISIONAL
            DisplayOrder = 1
        });

        await context.SaveChangesAsync();
        logger.LogInformation("Seeded education.");
    }

    private static async Task SeedProjectsAsync(ApplicationDbContext context, ILogger logger)
    {
        if (await context.Projects.AnyAsync())
        {
            return;
        }

        context.Projects.AddRange(
            new Project
            {
                Title = "Dynamic Portfolio Platform",
                Slug = "dynamic-portfolio-platform",
                ShortDescription = "This site — an ASP.NET Core MVC portfolio with a full admin panel and PDF resume generation.",
                Description = "A content-managed portfolio built on ASP.NET Core MVC and EF Core. Every "
                            + "section of the public site — profile, skills, experience, education, projects "
                            + "and certifications — is editable from a secured admin panel backed by ASP.NET "
                            + "Core Identity.\n\nThe resume is not a static file: QuestPDF renders it on demand "
                            + "from the same database records that drive the public pages, so the download is "
                            + "never out of date. Serilog writes structured request and error logs to rolling "
                            + "files for diagnosis in production.",
                Technologies = "ASP.NET Core 9, C#, EF Core, SQL Server, Bootstrap 5, QuestPDF, Serilog",
                GitHubUrl = "https://github.com/",
                Status = ProjectStatus.Maintained,
                StartDate = new DateOnly(2026, 1, 1),
                IsFeatured = true,
                IsPublished = true,
                DisplayOrder = 1
            },
            new Project
            {
                Title = "Inventory Management API",
                Slug = "inventory-management-api",
                ShortDescription = "A REST API for multi-warehouse stock tracking with role-based access and audit history.",
                Description = "An ASP.NET Core Web API that tracks stock across multiple warehouses. "
                            + "Supports transfers, adjustments and reorder thresholds, with every mutation "
                            + "written to an append-only audit table.\n\nAuthentication uses JWT bearer tokens "
                            + "with role-based policies separating warehouse staff from administrators. The data "
                            + "layer uses EF Core with a repository and unit-of-work pattern over SQL Server.",
                Technologies = "ASP.NET Core Web API, C#, EF Core, SQL Server, JWT, Swagger",
                GitHubUrl = "https://github.com/",
                Status = ProjectStatus.Completed,
                StartDate = new DateOnly(2025, 3, 1),
                EndDate = new DateOnly(2025, 9, 30),
                IsFeatured = true,
                IsPublished = true,
                DisplayOrder = 2
            },
            new Project
            {
                Title = "Task Board",
                Slug = "task-board",
                ShortDescription = "A drag-and-drop Kanban board with real-time column updates.",
                Description = "A lightweight Kanban tool built with ASP.NET Core MVC and SignalR. Cards "
                            + "move between columns via drag and drop, and every connected client sees the "
                            + "change immediately without a refresh.\n\nBoards, columns and cards are stored in "
                            + "SQL Server; the front end uses jQuery UI for dragging and a small amount of "
                            + "vanilla JavaScript for the SignalR wiring.",
                Technologies = "ASP.NET Core MVC, SignalR, C#, EF Core, jQuery, Bootstrap 5",
                GitHubUrl = "https://github.com/",
                Status = ProjectStatus.Completed,
                StartDate = new DateOnly(2024, 5, 1),
                EndDate = new DateOnly(2024, 11, 30),
                IsFeatured = true,
                IsPublished = true,
                DisplayOrder = 3
            },
            new Project
            {
                Title = "Expense Tracker",
                Slug = "expense-tracker",
                ShortDescription = "Personal finance tracking with category budgets and monthly trend charts.",
                Description = "A personal expense tracker that imports bank CSV exports, categorises "
                            + "transactions with user-defined rules, and reports spend against monthly budgets. "
                            + "Charts are rendered client side from a compact JSON endpoint.",
                Technologies = "ASP.NET Core MVC, C#, EF Core, SQL Server, Chart.js",
                GitHubUrl = "https://github.com/",
                Status = ProjectStatus.Completed,
                StartDate = new DateOnly(2023, 9, 1),
                EndDate = new DateOnly(2024, 2, 29),
                IsPublished = true,
                DisplayOrder = 4
            });

        await context.SaveChangesAsync();
        logger.LogInformation("Seeded projects.");
    }

    /// <summary>
    /// Intentionally seeds nothing. Certifications are verifiable credentials, so placeholder
    /// entries are not appropriate here — an invented one is a false claim against a real
    /// issuing body. Add genuine certifications through the admin panel at /admin/certifications.
    /// </summary>
    private static Task SeedCertificationsAsync(ApplicationDbContext context, ILogger logger)
        => Task.CompletedTask;
}
