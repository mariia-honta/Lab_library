namespace Domain.Books;

public class PrintDetails
{
    public int? PagesCount { get; private set; }
    public string? Language { get; private set; }
    public string? Isbn { get; private set; }
    public int? PublishedYear { get; private set; }

    private PrintDetails(int? pagesCount, string? language, string? isbn, int? publishedYear)
        => (PagesCount, Language, Isbn, PublishedYear) = (pagesCount, language, isbn, publishedYear);

    public static PrintDetails New(int? pagesCount, string? language, string? isbn, int? publishedYear)
        => new(pagesCount, language, isbn, publishedYear);

    public static PrintDetails Empty()
        => new(null, null, null, null);
}