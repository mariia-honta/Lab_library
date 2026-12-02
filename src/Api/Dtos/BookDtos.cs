using Domain.Books;

namespace Api.Dtos;

public record PrintDetailsDto(int? PagesCount, string? Language, string? Isbn, int? PublishedYear)
{
    public static PrintDetailsDto FromDomainModel(PrintDetails printDetails)
        => new(printDetails.PagesCount, printDetails.Language, printDetails.Isbn, printDetails.PublishedYear);

    public PrintDetails ToDomainModel()
        => PrintDetails.New(PagesCount, Language, Isbn, PublishedYear);
}

public record BookDto(
    Guid Id,
    string Title,
    string Description,
    int CopiesCount,
    bool IsAvailable,
    PublisherDto? Publisher,
    IReadOnlyList<GenreDto> Genres,
    IReadOnlyList<AuthorDto> Authors,
    IReadOnlyList<BookCoverDto> Covers,
    PrintDetailsDto PrintDetails,
    DateTime CreatedAt,
    DateTime? UpdatedAt)
{
    public static BookDto FromDomainModel(Book book)
        => new(
            book.Id.Value,
            book.Title,
            book.Description,
            book.CopiesCount,
            book.IsAvailable,
            book.Publisher is null ? null : PublisherDto.FromDomainModel(book.Publisher),
            book.BookGenres
                .Where(x => x.Genre is not null)
                .Select(x => GenreDto.FromDomainModel(x.Genre!))
                .ToList(),
            book.BookAuthors
                .Where(x => x.Author is not null)
                .Select(x => AuthorDto.FromDomainModel(x.Author!))
                .ToList(),
            book.Covers
                .OrderByDescending(x => x.UploadedAt)
                .Select(BookCoverDto.FromDomainModel)
                .ToList(),
            PrintDetailsDto.FromDomainModel(book.PrintDetails),
            book.CreatedAt,
            book.UpdatedAt);
}

public record CreateBookDto(
    string Title,
    string Description,
    int CopiesCount,
    Guid PublisherId,
    IReadOnlyList<Guid> GenreIds,
    IReadOnlyList<Guid> AuthorIds,
    PrintDetailsDto? PrintDetails);
    
public record UpdateBookDto(
    Guid Id,
    string Title,
    string Description,
    int CopiesCount,
    Guid PublisherId,
    IReadOnlyList<Guid> GenreIds,
    IReadOnlyList<Guid> AuthorIds,
    PrintDetailsDto? PrintDetails);
    
public record BookCoverDto(Guid Id, Guid BookId, string OriginalName, DateTime UploadedAt)
{
    public static BookCoverDto FromDomainModel(BookCover cover)
        => new(cover.Id.Value, cover.BookId.Value, cover.OriginalName, cover.UploadedAt);
}