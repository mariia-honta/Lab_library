using Domain.Publishers;

namespace Application.Publishers.Exceptions;

public abstract class PublisherException(PublisherId publisherId, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public PublisherId PublisherId { get; } = publisherId;
}

public class PublisherAlreadyExistsException(PublisherId publisherId)
    : PublisherException(publisherId, $"Publisher already exists under id {publisherId}");

public class PublisherNotFoundException(PublisherId publisherId)
    : PublisherException(publisherId, $"Publisher not found under id {publisherId}");

public class PublisherHasBooksException(PublisherId publisherId)
    : PublisherException(publisherId, $"Publisher under id {publisherId} has books and cannot be deleted");

public class PublisherUnhandledException(PublisherId publisherId, Exception? innerException = null)
    : PublisherException(publisherId, $"Unhandled exception under id {publisherId}", innerException);