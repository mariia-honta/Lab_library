using Domain.Books;

namespace Application.Common.Interfaces.Repositories;

public interface IBookCoverRepository
{
    Task<BookCover> Add(BookCover cover, CancellationToken cancellationToken);
}