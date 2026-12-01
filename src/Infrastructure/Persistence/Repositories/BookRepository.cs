using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Books;
using Microsoft.EntityFrameworkCore;
using LanguageExt;

namespace Infrastructure.Persistence.Repositories;

public class BookRepository(ApplicationDbContext context) : IBookRepository, IBookQueries
{
    public async Task<IReadOnlyList<Book>> GetAll(CancellationToken cancellationToken)
    {
        return await WithRelations(context.Books.AsNoTracking()).ToListAsync(cancellationToken);
    }
    
    public async Task<Option<Book>> GetById(BookId id, CancellationToken cancellationToken)
    {
        var entity = await WithRelations(context.Books)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        return entity ?? Option<Book>.None;
    }
    
    public async Task<Option<Book>> GetByTitle(string title, CancellationToken cancellationToken)
    {
        var entity = await context.Books
            .FirstOrDefaultAsync(x => x.Title.ToLower() == title.ToLower(), cancellationToken);

        return entity ?? Option<Book>.None;
    }
    
    public async Task<Book> Add(Book book, CancellationToken cancellationToken)
    {
        await context.Books.AddAsync(book, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return book;
    }

    public async Task<Book> Update(Book book, CancellationToken cancellationToken)
    {
        context.Books.Update(book);
        await context.SaveChangesAsync(cancellationToken);
        return book;
    }

    public async Task Delete(Book book, CancellationToken cancellationToken)
    {
        context.Books.Remove(book);
        await context.SaveChangesAsync(cancellationToken);
    }
    
    private static IQueryable<Book> WithRelations(IQueryable<Book> query)
        => query
            .Include(x => x.Publisher)
            .Include(x => x.BookGenres).ThenInclude(x => x.Genre)
            .Include(x => x.BookAuthors).ThenInclude(x => x.Author)
            .AsSplitQuery();
}