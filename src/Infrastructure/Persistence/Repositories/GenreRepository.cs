using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Genres;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class GenreRepository(ApplicationDbContext context) : IGenreRepository, IGenreQueries
{
    public async Task<IReadOnlyList<Genre>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Genres.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<Option<Genre>> GetById(GenreId id, CancellationToken cancellationToken)
    {
        var entity = await context.Genres.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        return entity ?? Option<Genre>.None;
    }
    
    public async Task<IReadOnlyList<Genre>> GetByIds(IReadOnlyCollection<GenreId> ids, CancellationToken cancellationToken)
    {
        return await context.Genres.Where(x => ids.Contains(x.Id)).ToListAsync(cancellationToken);
    }
    
    public async Task<Option<Genre>> GetByName(string name, CancellationToken cancellationToken)
    {
        var entity = await context.Genres.FirstOrDefaultAsync( x => x.Name.ToLower() == name.ToLower(), cancellationToken);
        return entity ?? Option<Genre>.None;
    }

    public async Task<bool> HasBooks(GenreId id, CancellationToken cancellationToken)
    {
        return await context.BookGenres.AnyAsync(x => x.GenreId == id, cancellationToken);
    }

    public async Task<Genre> Add(Genre genre, CancellationToken cancellationToken)
    {
        await context.Genres.AddAsync(genre, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return genre;
    }

    public async Task<Genre> Update(Genre genre, CancellationToken cancellationToken)
    {
        context.Genres.Update(genre);
        await context.SaveChangesAsync(cancellationToken);
        return genre;
    }

    public async Task Delete(Genre genre, CancellationToken cancellationToken)
    {
        context.Genres.Remove(genre);
        await context.SaveChangesAsync(cancellationToken);
    }
}