using Library.Application.Common;
using Library.Application.Events;
using Library.Domain.Lending;

namespace Library.Application.Lending;

/// <summary>Одна відповідальність: реєстрація нових читачів.</summary>
public sealed class ReaderRegistrationService(
    IReaderRepository readers, IUnitOfWork unitOfWork, IEventBus events, IClock clock)
    : IReaderRegistrationService
{
    public async Task<ReaderRegisteredDto> RegisterAsync(RegisterReaderCommand cmd, CancellationToken ct = default)
    {
        // Унікальність email уже перевірив RegisterReaderCommandValidator
        var reader = Reader.Register(cmd.FullName, Email.Create(cmd.Email), clock.Now);
        readers.Add(reader);
        await unitOfWork.SaveChangesAsync(ct);
        await events.PublishDomainEventsAsync(reader, ct);
        return reader.ToRegisteredDto();
    }
}
