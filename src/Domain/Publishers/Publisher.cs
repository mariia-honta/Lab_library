using Domain.Books;

namespace Domain.Publishers;

public class Publisher
{
    public PublisherId Id { get; }
    public string Name { get; private set; }
    public string? Country { get; private set; }
    public DateTime CreatedAt { get; }
    public DateTime? UpdatedAt { get; private set; }
    
    public ICollection<Book> Books { get; } = new List<Book>();

    private Publisher(PublisherId id, string name, string? country, DateTime createdAt, DateTime? updatedAt)
        => (Id, Name, Country, CreatedAt, UpdatedAt) = (id, name, country, createdAt, updatedAt);
    
    public static Publisher New(PublisherId id, string name, string? country)
    => new(id, name,NormalizeCountry(country), DateTime.UtcNow, null);
    
    public void UpdateDetails(string name, string? country) 
        => (Name,Country,UpdatedAt) = (name,NormalizeCountry(country) ,DateTime.UtcNow);
    
    private static string? NormalizeCountry(string? country)
        => string.IsNullOrWhiteSpace(country) ? null : country.Trim();
}