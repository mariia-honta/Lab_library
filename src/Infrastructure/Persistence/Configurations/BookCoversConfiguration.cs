using Domain.Books;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Infrastructure.Persistence.Configurations;

public class BookCoversConfiguration : IEntityTypeConfiguration<BookCover>
{
    public void Configure(EntityTypeBuilder<BookCover> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasConversion(x => x.Value, x => new BookCoverId(x));

        builder.Property(x => x.OriginalName)
            .HasColumnType("varchar(255)")
            .IsRequired();

        builder.Property(x => x.BookId).HasConversion(x => x.Value, x => new BookId(x));
        builder.HasOne(x => x.Book)
            .WithMany(x => x.Covers)
            .HasForeignKey(x => x.BookId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.UploadedAt)
            .HasConversion(new DateTimeUtcConverter())
            .HasDefaultValueSql("timezone('utc', now())")
            .IsRequired();
    }
}