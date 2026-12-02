using Application.Common.Interfaces.Repositories;
using Domain.Books;

namespace Infrastructure.Persistence.Repositories;

public class BookCoverRepository(ApplicationDbContext context) : IBookCoverRepository
{
    public async Task<BookCover> Add(BookCover cover, CancellationToken cancellationToken)
    {
        await context.BookCovers.AddAsync(cover, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return cover;
    }
}