using Domain.Authors;

namespace Application.Authors.Exceptions;

public abstract class AuthorException(AuthorId authorId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public AuthorId AuthorId { get; } = authorId;
}

public class AuthorNotFoundException(AuthorId authorId)
    : AuthorException(authorId, $"Author not found under id {authorId}");

public class AuthorHasBooksException(AuthorId authorId)
    : AuthorException(authorId, $"Author under id {authorId} has books and cannot be deleted");

public class AuthorUnhandledException(AuthorId authorId, Exception? innerException = null)
    : AuthorException(authorId, $"Unhandled exception under id {authorId}", innerException);