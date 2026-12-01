using Domain.Authors;
using Domain.Books;
using Domain.Genres;
using Domain.Publishers;

namespace Application.Books.Exceptions;

public abstract class BookException(BookId bookId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public BookId BookId { get; } = bookId;
}

public class BookAlreadyExistsException(BookId bookId)
    : BookException(bookId, $"Book already exists under id {bookId}");

public class BookNotFoundException(BookId bookId)
    : BookException(bookId, $"Book not found under id {bookId}");

public class BookUnhandledException(BookId bookId, Exception? innerException = null)
    : BookException(bookId, $"Unhandled exception under id {bookId}", innerException);
    
public class BookPublisherNotFoundException(BookId bookId, PublisherId publisherId)
    : BookException(bookId, $"Publisher not found under id {publisherId}")
{
    public PublisherId PublisherId { get; } = publisherId;
}

public class BookGenresNotFoundException(BookId bookId, IReadOnlyList<GenreId> missingGenreIds)
    : BookException(bookId, $"Genres not found: {string.Join(", ", missingGenreIds)}")
{
    public IReadOnlyList<GenreId> MissingGenreIds { get; } = missingGenreIds;
}

public class BookAuthorsNotFoundException(BookId bookId, IReadOnlyList<AuthorId> missingAuthorIds)
    : BookException(bookId, $"Authors not found: {string.Join(", ", missingAuthorIds)}")
{
    public IReadOnlyList<AuthorId> MissingAuthorIds { get; } = missingAuthorIds;
}    