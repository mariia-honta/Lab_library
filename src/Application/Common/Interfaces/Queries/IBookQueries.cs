using Domain.Books;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IBookQueries
{
    Task<IReadOnlyList<Book>> GetAll(CancellationToken cancellationToken);
    Task<Option<Book>> GetById(BookId id, CancellationToken cancellationToken);
}