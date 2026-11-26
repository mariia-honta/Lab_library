using Domain.Books;

namespace Tests.Data.Books;

public static class BooksTestData
{
    public static Book FirstTestBook() => Book.New(
        BookId.New(), "First test book", "First author", 2001, Genre.Fiction, "9780000000001", true);

    public static Book SecondTestBook() => Book.New(
        BookId.New(), "Second test book", "Second author", 2002, Genre.Science, "9780000000002", true);

    public static Book ThirdTestBook() => Book.New(
        BookId.New(), "Third test book", "Third author", 2003, Genre.History, "9780000000003", false);
}