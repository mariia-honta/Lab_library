using Domain.Books;

namespace Domain.Genres;

public class Genre
{
    public GenreId Id { get;}
    public string Name { get; private set; }
    public DateTime CreatedAt { get; }
    public DateTime? UpdatedAt { get; private set; }
    
    public ICollection<BookGenre> BookGenres { get; } = new List<BookGenre>();
    
    private Genre (GenreId id, string name, DateTime createdAt, DateTime? updatedAt) 
        => (Id, Name, CreatedAt, UpdatedAt) = (id, name, createdAt, updatedAt);
    
    public static Genre New(GenreId id, string name)
    => new (id, name, DateTime.UtcNow, null);

    public void UpdateDetails(string name) => (Name,UpdatedAt) = (name,DateTime.UtcNow);
}