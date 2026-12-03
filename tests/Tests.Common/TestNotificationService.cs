using Application.Common.Interfaces.Services;
using Domain.Books;

namespace Tests.Common;

public class TestNotificationService : INotificationService
{
    private readonly List<BookId> _createdBookIds = [];

    public IReadOnlyList<BookId> CreatedBookIds => _createdBookIds;

    public Task SendBookCreatedNotification(Book book, CancellationToken cancellationToken)
    {
        _createdBookIds.Add(book.Id);
        return Task.CompletedTask;
    }

    public void Clear() => _createdBookIds.Clear();
}