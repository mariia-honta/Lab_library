using System.Reflection;
using Domain.Authors;
using Domain.Books;
using Domain.Genres;
using Domain.Publishers;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> 
    options) : DbContext(options)
{
    public DbSet<Book> Books { get; init; }
    public DbSet<Genre> Genres { get; init; }
    public DbSet<Author> Authors { get; init; }
    public DbSet<Publisher> Publishers { get; init; }
    public DbSet<BookGenre> BookGenres { get; init; }
    public DbSet<BookAuthor> BookAuthors { get; init; }
    public DbSet<BookCover> BookCovers { get; init; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}