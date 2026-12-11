using System.Text.RegularExpressions;
using Library.Domain.SharedKernel;

namespace Library.Domain.Lending;

public sealed partial record Email
{
    public string Value { get; }

    private Email(string value) => Value = value;

    public static Email Create(string raw)
    {
        var value = raw.Trim().ToLowerInvariant();
        if (!EmailRegex().IsMatch(value))
            throw new DomainException($"Некоректна адреса електронної пошти: {raw}.");
        return new Email(value);
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();

    public override string ToString() => Value;
}
