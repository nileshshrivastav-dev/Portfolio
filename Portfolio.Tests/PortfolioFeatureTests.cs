using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Controllers;
using NUnit.Framework;

namespace Portfolio.Tests;

[TestFixture]
public class PortfolioFeatureTests
{
    [Test]
    public void CalendarReadsAllDayEventsAndSkipsInvalidDates()
    {
        var events = PublicDataController.ParseCalendar("BEGIN:VEVENT\r\nDTSTART;VALUE=DATE:20271029\r\nSUMMARY:Diwali\r\nEND:VEVENT\r\nBEGIN:VEVENT\nDTSTART:20270230\nSUMMARY:Bad date\n");
        Assert.That(events, Is.EqualTo(new[] { new PublicDataController.Holiday(new DateOnly(2027,10,29), "Diwali") }));
    }

    [Test]
    public async Task UnrelatedRequestsDoNotRequireAnalyticsStorage()
    {
        var context = new DefaultHttpContext();
        context.Request.Method = "GET";
        context.SetEndpoint(new Endpoint(null, new EndpointMetadataCollection(
            new ControllerActionDescriptor { ControllerName = "Resume", ActionName = "Preview" }), "Preview"));
        var called = false;
        var middleware = new TrafficMiddleware(_ => { called = true; return Task.CompletedTask; });
        await middleware.InvokeAsync(context, null!, null!);
        Assert.That(called, Is.True);
    }

    [TestCase("Android 10; Mobile", "Phone · Android")]
    [TestCase("iPhone like Mac OS X", "iPhone · iOS")]
    [TestCase("Windows NT 10.0", "PC · Windows")]
    [TestCase("", "Unknown device")]
    public void DeviceReportsOnlyRecognizedCategories(string agent, string expected) =>
        Assert.That(VisitorController.Device(agent), Is.EqualTo(expected));

    [Test]
    public void VisitsExpireAndAreBounded()
    {
        var now = DateTimeOffset.UtcNow;
        var rows = Enumerable.Range(0, 210).Select(i => new VisitDetails(Guid.NewGuid(), now.AddMinutes(-i),
            "192.0.2.1", "PC", null, "Home")).ToList();
        Assert.That(VisitStore.Retained(rows, now), Has.Count.EqualTo(200));
        Assert.That(VisitStore.Retained(rows, now.AddDays(7)), Is.Empty);
    }

    [Test]
    public void CountryLookupUsesRangeBoundariesAndAddressFamily()
    {
        byte[] data = new byte[70];
        data[0] = 4;
        data[13] = 8;
        data[29] = 8;
        data[32] = 9;
        data[33] = (byte)'U';
        data[34] = (byte)'S';
        data[35] = 6;
        data[36] = 32;
        data[52] = 33;
        data[68] = (byte)'I';
        data[69] = (byte)'N';
        using var stream = new MemoryStream(data);
        string? Find(string ip) => CountryIndex.Lookup(stream, System.Net.IPAddress.Parse(ip));
        Assert.That(Find("8.0.0.0"), Is.EqualTo("US"));
        Assert.That(Find("::ffff:8.0.0.9"), Is.EqualTo("US"));
        Assert.That(Find("8.0.0.10"), Is.Null);
        Assert.That(Find("2001::1"), Is.EqualTo("IN"));
    }

    [TestCase("DNT")]
    [TestCase("Sec-GPC")]
    public async Task PrivacySignalsSkipDetails(string signal)
    {
        var context = new DefaultHttpContext();
        context.Connection.RemoteIpAddress = System.Net.IPAddress.Loopback;
        context.Request.Headers[signal] = "1";
        var host = new Microsoft.AspNetCore.Builder.WebApplicationOptions();
        await using var app = Microsoft.AspNetCore.Builder.WebApplication.CreateBuilder(host).Build();
        var store = new VisitStore(app.Environment, Microsoft.Extensions.Logging.Abstractions.NullLogger<VisitStore>.Instance);
        await store.RecordAsync(context, "Home");
        Assert.That((await store.AccessAsync()).Rows, Is.Empty);
    }

    [Test]
    public void RemovalRequiresAdminAndForgeryProtection()
    {
        var method = typeof(VisitorController).GetMethod(nameof(VisitorController.Remove))!;
        var policy = method.GetCustomAttributes(typeof(Microsoft.AspNetCore.Authorization.AuthorizeAttribute), true)
            .Cast<Microsoft.AspNetCore.Authorization.AuthorizeAttribute>().Single();
        Assert.That(policy.Policy, Is.EqualTo(Portfolio.Helpers.AuthorizationPolicies.AdminOnly));
        Assert.That(method.IsDefined(typeof(Microsoft.AspNetCore.Mvc.ValidateAntiForgeryTokenAttribute), true), Is.True);
    }

    [TestCase("Chrome/127 Safari/537 Edg/127", "Edge")]
    [TestCase("Chrome/120 Safari/537", "Chrome")]
    [TestCase("FxiOS/7 Safari/601", "Firefox")]
    [TestCase("", "Unknown")]
    public void BrowserFamily(string agent, string expected) =>
        Assert.That(VisitStore.BrowserName(agent), Is.EqualTo(expected));

    [Test]
    public void AudienceUsesInactivityAndDeviceGroups()
    {
        var now = DateTimeOffset.UtcNow;
        VisitDetails At(int minutes, string device = "PC") =>
            new(Guid.NewGuid(), now.AddMinutes(-minutes), "192.0.2.1", device, null);
        Assert.That(VisitStore.Audience(new[] { At(30), At(0), At(42), At(7, "Phone") }, now),
            Is.EqualTo((1, 2, 1)));
        Assert.That(VisitStore.Audience(new[] { At(0), At(20), At(40) }, now), Is.EqualTo((1, 1, 0)));
    }
}
