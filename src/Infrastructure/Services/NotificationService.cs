using Application.Common.Interfaces.Services;
using Domain.Books;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class NotificationService(ILogger<NotificationService> logger) : INotificationService
{
    public Task SendBookCreatedNotification(Book book, CancellationToken cancellationToken)
    {
        logger.LogInformation("Notification: book {BookId} \"{Title}\" was created", book.Id, book.Title);
        return Task.CompletedTask;
    }
}