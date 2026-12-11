using Library.Domain.Catalog;
using Library.Domain.SharedKernel;

namespace Library.Domain.Tests;

public class BookTests
{
    private static readonly DateTime Now = new(2026, 11, 1, 10, 0, 0);

    private static Book NewBook(int copies = 1) =>
        Book.Create(Isbn.Create("978-0-13-468599-1"), "The Pragmatic Programmer", "D. Thomas", 2019, copies, Now);

    [Fact]
    public void Isbn_with_wrong_check_digit_is_rejected() =>
        Assert.Throws<DomainException>(() => Isbn.Create("978-0-13-468599-2"));

    [Fact]
    public void Cannot_take_copy_when_none_available()
    {
        var book = NewBook(copies: 1);
        book.TakeCopy();

        var ex = Assert.Throws<DomainException>(book.TakeCopy);
        Assert.Contains("Немає вільних примірників", ex.Message);
    }

    [Fact]
    public void Returned_copy_becomes_available_again()
    {
        var book = NewBook(copies: 2);
        book.TakeCopy();
        book.ReturnCopy();

        Assert.Equal(2, book.AvailableCopies);
    }

    [Fact]
    public void Publication_year_cannot_be_in_the_future()
    {
        // Поточна дата передається ззовні, тому тест не залежить від того, коли його запущено
        var ex = Assert.Throws<DomainException>(() =>
            Book.Create(Isbn.Create("9780132350884"), "Clean Code", "R. Martin", 2027, 1, Now));
        Assert.Contains("рік", ex.Message);
    }
}
