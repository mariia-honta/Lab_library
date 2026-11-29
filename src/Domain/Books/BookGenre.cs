using Domain.Genres;

namespace Domain.Books;

public class BookGenre
{
    public BookId BookId { get; }
    public GenreId GenreId { get; }

    public Book? Book { get; } = null;
    public Genre? Genre { get; } = null;

    private BookGenre(BookId bookId, GenreId genreId)
        => (BookId, GenreId) = (bookId, genreId);

    public static BookGenre New(BookId bookId, GenreId genreId)
        => new(bookId, genreId);
}