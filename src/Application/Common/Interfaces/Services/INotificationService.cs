using Domain.Books;

namespace Application.Common.Interfaces.Services;

public interface INotificationService
{
    Task SendBookCreatedNotification(Book book, CancellationToken cancellationToken);
}