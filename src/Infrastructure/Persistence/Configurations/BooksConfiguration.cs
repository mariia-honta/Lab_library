using Domain.Books;
using Domain.Publishers;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class BooksConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new BookId(x));

        builder.Property(x => x.Title)
            .HasColumnType("varchar(255)")
            .IsRequired();
        builder.HasIndex(x => x.Title).IsUnique();

        builder.Property(x => x.Description)
            .HasColumnType("varchar(500)")
            .IsRequired();

        builder.Property(x => x.CopiesCount).IsRequired();
        builder.ToTable(table =>
            table.HasCheckConstraint("ck_books_copies_count", "copies_count >= 0"));

        builder.Property(x => x.PublisherId).HasConversion(x => x.Value, x => new PublisherId(x));
        builder.HasOne(x => x.Publisher)
            .WithMany(x => x.Books)
            .HasForeignKey(x => x.PublisherId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.CreatedAt)
            .HasConversion(new DateTimeUtcConverter())
            .HasDefaultValueSql("timezone('utc', now())")
            .IsRequired();

        builder.Property(x => x.UpdatedAt)
            .HasConversion(new DateTimeUtcConverter());

        builder.Ignore(x => x.IsAvailable);

        builder.OwnsOne(x => x.PrintDetails, printDetailsBuilder =>
        {
            printDetailsBuilder.ToJson("print_details");
            printDetailsBuilder.Property(x => x.PagesCount).HasJsonPropertyName("pagesCount");
            printDetailsBuilder.Property(x => x.Language).HasJsonPropertyName("language");
            printDetailsBuilder.Property(x => x.Isbn).HasJsonPropertyName("isbn");
            printDetailsBuilder.Property(x => x.PublishedYear).HasJsonPropertyName("publishedYear");
        });
    }
}