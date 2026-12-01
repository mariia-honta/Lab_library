using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Publishers;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class PublisherRepository(ApplicationDbContext context) : IPublisherRepository, IPublisherQueries
{
    public async Task<IReadOnlyList<Publisher>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Publishers.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<Option<Publisher>> GetById(PublisherId id, CancellationToken cancellationToken)
    {
        var entity = await context.Publishers.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        return entity ?? Option<Publisher>.None;
    }

    public async Task<Option<Publisher>> GetByName(string name, CancellationToken cancellationToken)
    {
        var entity = await context.Publishers.
            FirstOrDefaultAsync(x => x.Name.ToLower() == name.ToLower(), cancellationToken);
        return entity ?? Option<Publisher>.None;
    }

    public async Task<bool> HasBooks(PublisherId id, CancellationToken cancellationToken)
    {
        return  await context.Books.AnyAsync(x => x.PublisherId == id, cancellationToken);
    }
    
    public async Task<Publisher> Add(Publisher publisher, CancellationToken cancellationToken)
    {
        await context.Publishers.AddAsync(publisher, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return publisher;
    }

    public async Task<Publisher> Update(Publisher publisher, CancellationToken cancellationToken)
    {
        context.Publishers.Update(publisher);
        await context.SaveChangesAsync(cancellationToken);
        return publisher;
    }

    public async Task Delete(Publisher publisher, CancellationToken cancellationToken)
    {
        context.Publishers.Remove(publisher);
        await context.SaveChangesAsync(cancellationToken);
    }
}