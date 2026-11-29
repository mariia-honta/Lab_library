namespace Domain.Books;

public class BookCover
{
    public BookCoverId Id { get; }
    public string OriginalName { get; }
    public BookId BookId { get; }
    public DateTime UploadedAt { get; }

    public Book? Book { get; } = null;

    private BookCover(BookCoverId id, string originalName, BookId bookId, DateTime uploadedAt)
        => (Id, OriginalName, BookId, UploadedAt) = (id, originalName, bookId, uploadedAt);

    public static BookCover New(BookCoverId id, string originalName, BookId bookId)
        => new(id, originalName, bookId, DateTime.UtcNow);

    public string GetStoragePath()
        => $"{BookId}/{Id}{Path.GetExtension(OriginalName)}";
}