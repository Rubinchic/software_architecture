using Library.Application.Catalog;
using Microsoft.AspNetCore.Mvc;

namespace Library.WebApi.Controllers;

/// <summary>
/// Контролер не містить перевірок: команду валідує AddBookCommandValidator
/// (через FluentValidationFilter) ще до виклику дії.
/// </summary>
[ApiController]
[Route("api/catalog/books")]
public sealed class BooksController(ICatalogService catalog) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<BookSummaryDto>> GetAll(CancellationToken ct) => catalog.GetBooksAsync(ct);

    [HttpGet("{id:guid}")]
    public Task<BookDetailsDto> Get(Guid id, CancellationToken ct) => catalog.GetBookAsync(id, ct);

    [HttpPost]
    [ProducesResponseType<BookDetailsDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Add(AddBookCommand command, CancellationToken ct)
    {
        var book = await catalog.AddBookAsync(command, ct);
        return CreatedAtAction(nameof(Get), new { id = book.Id }, book);
    }

    [HttpPost("{id:guid}/copies")]
    public Task<BookDetailsDto> AddCopies(Guid id, [FromQuery] int count, CancellationToken ct) =>
        catalog.AddCopiesAsync(id, count, ct);
}
