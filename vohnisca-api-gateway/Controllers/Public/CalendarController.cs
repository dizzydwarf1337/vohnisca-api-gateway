using System.Text;
using Application.Queries.User.User.Schedule;
using Microsoft.AspNetCore.Mvc;

namespace vohnisca_api_gateway.Controllers.Public;

// What Google, Apple and Outlook calendars subscribe to: a file by a secret address, not the envelope.
[Route("public/calendar")]
public class CalendarController : BaseController
{
    [HttpGet("{key}.ics")]
    public async Task<IActionResult> GetCalendar(string key)
    {
        var calendar = await Send(new GetCalendar { Key = key });
        if (!calendar.IsSuccess) return StatusCode(calendar.StatusCode, calendar);
        Response.Headers.CacheControl = "private, max-age=300";
        return Content(calendar.Value, "text/calendar", Encoding.UTF8);
    }
}
