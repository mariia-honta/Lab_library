using Domain.Authors;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IAuthorQueries
{
    Task<IReadOnlyList<Author>> GetAll(CancellationToken cancellationToken);
    Task<Option<Author>> GetById(AuthorId id, CancellationToken cancellationToken);
}