using Library.Domain.SharedKernel;

namespace Library.Domain.Catalog;

/// <summary>Value Object: міжнародний стандартний номер книги (ISBN-13).</summary>
public sealed record Isbn
{
    public string Value { get; }

    private Isbn(string value) => Value = value;

    public static Isbn Create(string raw)
    {
        var digits = new string(raw.Where(char.IsDigit).ToArray());

        if (digits.Length != 13)
            throw new DomainException("ISBN повинен містити 13 цифр.");

        var sum = 0;
        for (var i = 0; i < 12; i++)
            sum += (digits[i] - '0') * (i % 2 == 0 ? 1 : 3);

        var checkDigit = (10 - sum % 10) % 10;
        if (checkDigit != digits[12] - '0')
            throw new DomainException($"Некоректна контрольна цифра ISBN: {raw}.");

        return new Isbn(digits);
    }

    public override string ToString() => Value;
}
