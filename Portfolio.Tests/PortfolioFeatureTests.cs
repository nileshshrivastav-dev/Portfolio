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
        await middleware.InvokeAsync(context, null!);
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
            "192.0.2.1", "PC", null, null, null, null, null)).ToList();
        Assert.That(VisitStore.Retained(rows, now), Has.Count.EqualTo(200));
        Assert.That(VisitStore.Retained(rows, now.AddDays(7)), Is.Empty);
        Assert.That(VisitorController.Round(30.71234m), Is.EqualTo(30.7m));
    }

    [Test]
    public async Task NoConsentRejectsBeforeAnyStorageAccess()
    {
        var controller = new VisitorController(null!, null!);
        Assert.That(await controller.Share(new VisitInput()), Is.InstanceOf<Microsoft.AspNetCore.Mvc.BadRequestResult>());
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
}
