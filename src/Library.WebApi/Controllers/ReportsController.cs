using Library.Application.Reporting;
using Microsoft.AspNetCore.Mvc;

namespace Library.WebApi.Controllers;

[ApiController]
[Route("api/reports")]
public sealed class ReportsController(IStatisticsReader statistics) : ControllerBase
{
    [HttpGet("statistics")]
    public LibraryStatistics Statistics() => statistics.Get();
}
