using Domain.Books;

namespace Domain.Authors;

public class Author
{
    public AuthorId Id { get; }
    public string FullName { get; private set; }
    public string? Country { get; private set; }
    public int? BirthYear { get; private set; }
    public DateTime CreatedAt { get; }
    public DateTime? UpdatedAt { get; private set; }
    
    public ICollection<BookAuthor> BookAuthors { get; } = new List<BookAuthor>();

    private Author(AuthorId id, string fullName, string? country, int? birthYear, DateTime createdAt, DateTime? updatedAt)
        => (Id, FullName, Country, BirthYear, CreatedAt, UpdatedAt) = (id, fullName, country, birthYear, createdAt, updatedAt);

    public static Author New(AuthorId id, string fullName, string? country, int? birthYear)
        => new(id, fullName, NormalizeCountry(country), birthYear, DateTime.UtcNow, null);

    public void UpdateDetails(string fullName, string? country, int? birthYear)
    => (FullName,Country,BirthYear,UpdatedAt) = (fullName, NormalizeCountry(country), birthYear, DateTime.UtcNow);
    
    private static string? NormalizeCountry(string? country)
        => string.IsNullOrWhiteSpace(country) ? null : country.Trim();
}