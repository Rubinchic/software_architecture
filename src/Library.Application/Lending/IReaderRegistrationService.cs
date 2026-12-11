namespace Library.Application.Lending;

public interface IReaderRegistrationService
{
    Task<ReaderRegisteredDto> RegisterAsync(RegisterReaderCommand cmd, CancellationToken ct = default);
}
