using Library.Application.Lending;
using Microsoft.AspNetCore.Mvc;

namespace Library.WebApi.Controllers;

[ApiController]
[Route("api/lending/readers")]
public sealed class ReadersController(IReaderRegistrationService registration, ILoanQueryService loanQueries)
    : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<ReaderRegisteredDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(RegisterReaderCommand command, CancellationToken ct)
    {
        var reader = await registration.RegisterAsync(command, ct);
        return Created($"/api/lending/readers/{reader.Id}", reader);
    }

    [HttpGet("{id:guid}/loans")]
    public Task<IReadOnlyList<ActiveLoanDto>> ActiveLoans(Guid id, CancellationToken ct) =>
        loanQueries.GetActiveLoansAsync(id, ct);
}
