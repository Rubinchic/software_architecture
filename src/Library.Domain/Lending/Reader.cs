using Library.Domain.SharedKernel;

namespace Library.Domain.Lending;

/// <summary>Агрегат контексту Lending: читач бібліотеки.</summary>
public sealed class Reader : AggregateRoot<ReaderId>
{
    public string FullName { get; private set; }
    public Email Email { get; private set; }
    public bool IsBlocked { get; private set; }

    private Reader(ReaderId id, string fullName, Email email)
    {
        Id = id;
        FullName = fullName;
        Email = email;
    }

    public static Reader Register(string fullName, Email email, DateTime now)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new DomainException("ПІБ читача є обов'язковим.");

        var reader = new Reader(ReaderId.New(), fullName.Trim(), email);
        reader.Raise(new ReaderRegisteredEvent(reader.Id, now));
        return reader;
    }

    public void Block() => IsBlocked = true;

    public void Unblock() => IsBlocked = false;
}
