using Domain.Authors;

namespace Domain.Books;

public class BookAuthor
{
    public BookId BookId { get; }
    public AuthorId AuthorId { get; }

    public Book? Book { get; } = null;
    public Author? Author { get; } = null;

    private BookAuthor(BookId bookId, AuthorId authorId)
        => (BookId, AuthorId) = (bookId, authorId);

    public static BookAuthor New(BookId bookId, AuthorId authorId)
        => new(bookId, authorId);
}