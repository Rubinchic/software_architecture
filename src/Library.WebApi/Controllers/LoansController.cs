using Library.Application.Lending;
using Microsoft.AspNetCore.Mvc;

namespace Library.WebApi.Controllers;

[ApiController]
[Route("api/lending/loans")]
public sealed class LoansController(ILoanService loans) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<LoanIssuedDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Issue(IssueLoanCommand command, CancellationToken ct)
    {
        var loan = await loans.IssueAsync(command, ct);
        return Created($"/api/lending/loans/{loan.Id}", loan);
    }

    [HttpPost("{id:guid}/return")]
    public Task<LoanReturnedDto> Return(Guid id, CancellationToken ct) => loans.ReturnAsync(id, ct);
}
