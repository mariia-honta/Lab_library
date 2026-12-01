using Domain.Authors;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IAuthorRepository
{
    Task<Option<Author>> GetById(AuthorId id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Author>> GetByIds(IReadOnlyCollection<AuthorId> ids, CancellationToken cancellationToken);
    Task<bool> HasBooks(AuthorId id, CancellationToken cancellationToken);
    Task<Author> Add(Author author, CancellationToken cancellationToken);
    Task<Author> Update(Author author, CancellationToken cancellationToken);
    Task Delete(Author author, CancellationToken cancellationToken);
}