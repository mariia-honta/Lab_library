using Domain.Books;
using Domain.Genres;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Infrastructure.Persistence.Configurations;

public class BookGenresConfiguration : IEntityTypeConfiguration<BookGenre>
{
    public void Configure(EntityTypeBuilder<BookGenre> builder)
    {
        builder.HasKey(x => new { x.BookId, x.GenreId });

        builder.Property(x => x.BookId).HasConversion(x => x.Value, x => new BookId(x));
        builder.HasOne(x => x.Book)
            .WithMany(x => x.BookGenres)
            .HasForeignKey(x => x.BookId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.GenreId).HasConversion(x => x.Value, x => new GenreId(x));
        builder.HasOne(x => x.Genre)
            .WithMany(x => x.BookGenres)
            .HasForeignKey(x => x.GenreId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}