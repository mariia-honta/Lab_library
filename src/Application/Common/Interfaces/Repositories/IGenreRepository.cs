using Domain.Genres;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IGenreRepository
{
    Task<Option<Genre>> GetById(GenreId id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Genre>> GetByIds(IReadOnlyCollection<GenreId> ids, CancellationToken cancellationToken);
    Task<Option<Genre>> GetByName(string name, CancellationToken cancellationToken);
    Task<bool> HasBooks(GenreId id, CancellationToken cancellationToken);
    Task<Genre> Add(Genre genre, CancellationToken cancellationToken);
    Task<Genre> Update(Genre genre, CancellationToken cancellationToken);
    Task Delete(Genre genre, CancellationToken cancellationToken);
}