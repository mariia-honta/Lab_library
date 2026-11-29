using Domain.Authors;
using Domain.Genres;
using Domain.Publishers;

namespace Domain.Books;

public class Book
{
    public BookId Id { get; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public int CopiesCount { get; private set; }
    public PublisherId PublisherId { get; private set; }
    public PrintDetails PrintDetails { get; private set; } = PrintDetails.Empty();
    public DateTime CreatedAt { get; }
    public DateTime? UpdatedAt { get; private set; }

    public bool IsAvailable => CopiesCount > 0;

    public Publisher? Publisher { get; } = null;
    public ICollection<BookGenre> BookGenres { get; } = new List<BookGenre>();
    public ICollection<BookAuthor> BookAuthors { get; } = new List<BookAuthor>();
    public ICollection<BookCover> Covers { get; } = new List<BookCover>();

    private Book(BookId id, string title, string description, int copiesCount, PublisherId publisherId, DateTime createdAt, DateTime? updatedAt)
        => (Id, Title, Description, CopiesCount, PublisherId, CreatedAt, UpdatedAt)
            = (id, title, description, copiesCount, publisherId, createdAt, updatedAt);

    public static Book New(BookId id, string title, string description, int copiesCount, PublisherId publisherId, PrintDetails? printDetails)
        => new(id, title, description, copiesCount, publisherId, DateTime.UtcNow, null)
        {
            PrintDetails = printDetails ?? PrintDetails.Empty()
        };
    
    public void UpdateDetails(string title, string description, int copiesCount, PublisherId publisherId, PrintDetails? printDetails)
        => (Title, Description, CopiesCount, PublisherId, PrintDetails,UpdatedAt) 
            = (title, description, copiesCount, publisherId, printDetails ?? PrintDetails.Empty(),DateTime.UtcNow);
    
    public void SetGenres(IReadOnlyCollection<GenreId> genreIds)
    {
        var toRemove = BookGenres.Where(x => !genreIds.Contains(x.GenreId)).ToList();
        foreach (var link in toRemove)
        {
            BookGenres.Remove(link);
        }

        var existingIds = BookGenres.Select(x => x.GenreId).ToList();
        foreach (var genreId in genreIds.Where(x => !existingIds.Contains(x)).Distinct())
        {
            BookGenres.Add(BookGenre.New(Id, genreId));
        }
    }

    public void SetAuthors(IReadOnlyCollection<AuthorId> authorIds)
    {
        var toRemove = BookAuthors.Where(x => !authorIds.Contains(x.AuthorId)).ToList();
        foreach (var link in toRemove)
        {
            BookAuthors.Remove(link);
        }

        var existingIds = BookAuthors.Select(x => x.AuthorId).ToList();
        foreach (var authorId in authorIds.Where(x => !existingIds.Contains(x)).Distinct())
        {
            BookAuthors.Add(BookAuthor.New(Id, authorId));
        }
    }

}