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
}
