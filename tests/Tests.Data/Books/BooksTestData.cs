using Domain.Authors;
using Domain.Books;
using Domain.Genres;
using Domain.Publishers;

namespace Tests.Data.Books;

public static class BooksTestData
{
    public static Book FirstTestBook(
        PublisherId publisherId,
        IReadOnlyCollection<GenreId> genreIds,
        IReadOnlyCollection<AuthorId> authorIds)
    {
        var book = Book.New(
            BookId.New(),
            "Колонія",
            "Науково-фантастичний роман про колонізацію Марса",
            5,
            publisherId,
            PrintDetails.New(480, "uk", "978-617-12-0001-1", 2023));

        book.SetGenres(genreIds);
        book.SetAuthors(authorIds);
        return book;
    }

    public static Book SecondTestBook(
        PublisherId publisherId,
        IReadOnlyCollection<GenreId> genreIds,
        IReadOnlyCollection<AuthorId> authorIds)
    {
        var book = Book.New(
            BookId.New(),
            "Маруся Чурай",
            "Історичний роман у віршах",
            0,
            publisherId,
            PrintDetails.Empty());

        book.SetGenres(genreIds);
        book.SetAuthors(authorIds);
        return book;
    }
}