using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Authors;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class AuthorRepository(ApplicationDbContext context) : IAuthorRepository, IAuthorQueries
{
    public async Task<IReadOnlyList<Author>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Authors.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<Option<Author>> GetById(AuthorId id, CancellationToken cancellationToken)
    {
        var entity = await context.Authors.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        return entity ?? Option<Author>.None;
    } 
    
    public async Task<IReadOnlyList<Author>> GetByIds(IReadOnlyCollection<AuthorId> ids, CancellationToken cancellationToken)
    {
        return await context.Authors.Where(x => ids.Contains(x.Id)).ToListAsync(cancellationToken);
    }

    public async Task<bool> HasBooks(AuthorId id, CancellationToken cancellationToken)
    {
        return await context.BookAuthors.AnyAsync(x => x.AuthorId == id, cancellationToken);
    }

    public async Task<Author> Add(Author author, CancellationToken cancellationToken)
    {
        await context.Authors.AddAsync(author, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return author;
    }

    public async Task<Author> Update(Author author, CancellationToken cancellationToken)
    {
        context.Authors.Update(author);
        await context.SaveChangesAsync(cancellationToken);
        return author;
    }

    public async Task Delete(Author author, CancellationToken cancellationToken)
    {
        context.Authors.Remove(author);
        await context.SaveChangesAsync(cancellationToken);
    }
}