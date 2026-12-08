using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Authors;
using Domain.Books;
using Domain.Genres;
using Domain.Publishers;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Authors;
using Tests.Data.Books;
using Tests.Data.Genres;
using Tests.Data.Publishers;
using Xunit;
namespace Api.Tests.Integration.Books;

public class BooksControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly Publisher _firstPublisher;
    private readonly Publisher _secondPublisher;

    private readonly Genre _firstGenre;
    private readonly Genre _secondGenre;
    private readonly Genre _thirdGenre;

    private readonly Author _firstAuthor;
    private readonly Author _secondAuthor;
    private readonly Author _thirdAuthor;

    private readonly Book _existingBook;
    private readonly Book _newBook;

    private readonly string _bookRoute;

    public BooksControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstPublisher = PublishersTestData.FirstTestPublisher();
        _secondPublisher = PublishersTestData.SecondTestPublisher();

        _firstGenre = GenresTestData.FirstTestGenre();
        _secondGenre = GenresTestData.SecondTestGenre();
        _thirdGenre = GenresTestData.ThirdTestGenre();

        _firstAuthor = AuthorsTestData.FirstTestAuthor();
        _secondAuthor = AuthorsTestData.SecondTestAuthor();
        _thirdAuthor = AuthorsTestData.ThirdTestAuthor();

        _existingBook = BooksTestData.SecondTestBook(
            _firstPublisher.Id, [_firstGenre.Id, _secondGenre.Id], [_firstAuthor.Id, _secondAuthor.Id]);
        _newBook = BooksTestData.FirstTestBook(
            _secondPublisher.Id, [_secondGenre.Id, _thirdGenre.Id], [_firstAuthor.Id]);

        _bookRoute = "books";
    }
    
    [Fact]
    public async Task ShouldCreateBook()
    {
        // Arrange
        var request = new CreateBookDto(
            Title: _newBook.Title,
            Description: _newBook.Description,
            CopiesCount: _newBook.CopiesCount,
            PublisherId: _secondPublisher.Id.Value,
            GenreIds: [_secondGenre.Id.Value, _thirdGenre.Id.Value],
            AuthorIds: [_firstAuthor.Id.Value],
            PrintDetails: PrintDetailsDto.FromDomainModel(_newBook.PrintDetails));

        // Act
        var response = await Client.PostAsJsonAsync(_bookRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseDto = await response.Content.ReadFromJsonAsync<BookDto>();
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().NotBeEmpty();
        responseDto.Title.Should().Be(_newBook.Title);
        responseDto.Description.Should().Be(_newBook.Description);
        responseDto.CopiesCount.Should().Be(_newBook.CopiesCount);
        responseDto.IsAvailable.Should().BeTrue();
        responseDto.Publisher!.Id.Should().Be(_secondPublisher.Id.Value);
        responseDto.Genres.Select(x => x.Id).Should().BeEquivalentTo(new[] { _secondGenre.Id.Value, _thirdGenre.Id.Value });
        responseDto.Authors.Select(x => x.Id).Should().BeEquivalentTo(new[] { _firstAuthor.Id.Value });
        responseDto.PrintDetails.Should().BeEquivalentTo(request.PrintDetails);
        responseDto.Covers.Should().BeEmpty();
        responseDto.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(10));
        responseDto.UpdatedAt.Should().BeNull();

        var bookId = new BookId(responseDto.Id);
        var dbBook = await Context.Books
            .Include(x => x.BookGenres)
            .Include(x => x.BookAuthors)
            .SingleAsync(x => x.Id == bookId);

        dbBook.Title.Should().Be(_newBook.Title);
        dbBook.Description.Should().Be(_newBook.Description);
        dbBook.CopiesCount.Should().Be(_newBook.CopiesCount);
        dbBook.PublisherId.Should().Be(_secondPublisher.Id);
        dbBook.PrintDetails.Should().BeEquivalentTo(_newBook.PrintDetails);
        dbBook.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(10));
        dbBook.UpdatedAt.Should().BeNull();
        dbBook.BookGenres.Select(x => x.GenreId).Should().BeEquivalentTo(new[] { _secondGenre.Id, _thirdGenre.Id });
        dbBook.BookAuthors.Select(x => x.AuthorId).Should().BeEquivalentTo(new[] { _firstAuthor.Id });

        NotificationService.CreatedBookIds.Should().ContainSingle().Which.Should().Be(bookId);
    }

    [Fact]
    public async Task ShouldCreateBookWithoutPrintDetails()
    {
        // Arrange
        var request = new CreateBookDto(
            Title: _newBook.Title,
            Description: _newBook.Description,
            CopiesCount: _newBook.CopiesCount,
            PublisherId: _secondPublisher.Id.Value,
            GenreIds: [_secondGenre.Id.Value],
            AuthorIds: [_firstAuthor.Id.Value],
            PrintDetails: null);

        // Act
        var response = await Client.PostAsJsonAsync(_bookRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseDto = await response.Content.ReadFromJsonAsync<BookDto>();
        responseDto.Should().NotBeNull();
        responseDto!.PrintDetails.PagesCount.Should().BeNull();
        responseDto.PrintDetails.Language.Should().BeNull();
        responseDto.PrintDetails.Isbn.Should().BeNull();
        responseDto.PrintDetails.PublishedYear.Should().BeNull();

        var dbBook = await Context.Books.SingleAsync(x => x.Id == new BookId(responseDto.Id));
        dbBook.Title.Should().Be(_newBook.Title);
        dbBook.PrintDetails.PagesCount.Should().BeNull();
        dbBook.PrintDetails.Language.Should().BeNull();
        dbBook.PrintDetails.Isbn.Should().BeNull();
        dbBook.PrintDetails.PublishedYear.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotCreateBookBecauseTitleAlreadyTaken()
    {
        // Arrange
        var request = new CreateBookDto(
            Title: _existingBook.Title,
            Description: _newBook.Description,
            CopiesCount: _newBook.CopiesCount,
            PublisherId: _secondPublisher.Id.Value,
            GenreIds: [_secondGenre.Id.Value],
            AuthorIds: [_firstAuthor.Id.Value],
            PrintDetails: null);

        // Act
        var response = await Client.PostAsJsonAsync(_bookRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbBook = await Context.Books.SingleAsync();
        dbBook.Id.Should().Be(_existingBook.Id);
        NotificationService.CreatedBookIds.Should().BeEmpty();
    }

    [Fact]
    public async Task ShouldNotCreateBookBecauseTitleAlreadyTakenIgnoringCase()
    {
        // Arrange
        var request = new CreateBookDto(
            Title: _existingBook.Title.ToUpper(),
            Description: _newBook.Description,
            CopiesCount: _newBook.CopiesCount,
            PublisherId: _secondPublisher.Id.Value,
            GenreIds: [_secondGenre.Id.Value],
            AuthorIds: [_firstAuthor.Id.Value],
            PrintDetails: null);

        // Act
        var response = await Client.PostAsJsonAsync(_bookRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbBook = await Context.Books.SingleAsync();
        dbBook.Id.Should().Be(_existingBook.Id);
        NotificationService.CreatedBookIds.Should().BeEmpty();
    }

    [Fact]
    public async Task ShouldNotCreateBookBecausePublisherNotFound()
    {
        // Arrange
        var request = new CreateBookDto(
            Title: _newBook.Title,
            Description: _newBook.Description,
            CopiesCount: _newBook.CopiesCount,
            PublisherId: PublisherId.New().Value,
            GenreIds: [_secondGenre.Id.Value],
            AuthorIds: [_firstAuthor.Id.Value],
            PrintDetails: null);

        // Act
        var response = await Client.PostAsJsonAsync(_bookRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var dbBook = await Context.Books.SingleAsync();
        dbBook.Id.Should().Be(_existingBook.Id);
        NotificationService.CreatedBookIds.Should().BeEmpty();
    }

    [Fact]
    public async Task ShouldNotCreateBookBecauseGenreNotFound()
    {
        // Arrange
        var request = new CreateBookDto(
            Title: _newBook.Title,
            Description: _newBook.Description,
            CopiesCount: _newBook.CopiesCount,
            PublisherId: _secondPublisher.Id.Value,
            GenreIds: [_secondGenre.Id.Value, GenreId.New().Value],
            AuthorIds: [_firstAuthor.Id.Value],
            PrintDetails: null);

        // Act
        var response = await Client.PostAsJsonAsync(_bookRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var dbBook = await Context.Books.SingleAsync();
        dbBook.Id.Should().Be(_existingBook.Id);
        NotificationService.CreatedBookIds.Should().BeEmpty();
    }

    [Fact]
    public async Task ShouldNotCreateBookBecauseAuthorNotFound()
    {
        // Arrange
        var request = new CreateBookDto(
            Title: _newBook.Title,
            Description: _newBook.Description,
            CopiesCount: _newBook.CopiesCount,
            PublisherId: _secondPublisher.Id.Value,
            GenreIds: [_secondGenre.Id.Value],
            AuthorIds: [AuthorId.New().Value],
            PrintDetails: null);

        // Act
        var response = await Client.PostAsJsonAsync(_bookRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var dbBook = await Context.Books.SingleAsync();
        dbBook.Id.Should().Be(_existingBook.Id);
        NotificationService.CreatedBookIds.Should().BeEmpty();
    }

    [Fact]
    public async Task ShouldNotCreateBookBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new CreateBookDto(
            Title: _newBook.Title,
            Description: _newBook.Description,
            CopiesCount: _newBook.CopiesCount,
            PublisherId: _secondPublisher.Id.Value,
            GenreIds: [],
            AuthorIds: [_firstAuthor.Id.Value],
            PrintDetails: null);

        // Act
        var response = await Client.PostAsJsonAsync(_bookRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dbBook = await Context.Books.SingleAsync();
        dbBook.Id.Should().Be(_existingBook.Id);
        NotificationService.CreatedBookIds.Should().BeEmpty();
    }
    
    [Fact]
    public async Task ShouldUpdateBook()
    {
        // Arrange
        var request = new UpdateBookDto(
            Id: _existingBook.Id.Value,
            Title: "Маруся Чурай. Нове видання",
            Description: "Оновлений опис книги",
            CopiesCount: 3,
            PublisherId: _secondPublisher.Id.Value,
            GenreIds: [_secondGenre.Id.Value, _thirdGenre.Id.Value],
            AuthorIds: [_secondAuthor.Id.Value, _thirdAuthor.Id.Value],
            PrintDetails: new PrintDetailsDto(256, "uk", "978-966-03-0001-1", 2021));

        // Act
        var response = await Client.PutAsJsonAsync(_bookRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseDto = await response.Content.ReadFromJsonAsync<BookDto>();
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().Be(_existingBook.Id.Value);
        responseDto.Title.Should().Be(request.Title);
        responseDto.Description.Should().Be(request.Description);
        responseDto.CopiesCount.Should().Be(request.CopiesCount);
        responseDto.IsAvailable.Should().BeTrue();
        responseDto.Publisher!.Id.Should().Be(_secondPublisher.Id.Value);
        responseDto.Genres.Select(x => x.Id).Should().BeEquivalentTo(new[] { _secondGenre.Id.Value, _thirdGenre.Id.Value });
        responseDto.Authors.Select(x => x.Id).Should().BeEquivalentTo(new[] { _secondAuthor.Id.Value, _thirdAuthor.Id.Value });
        responseDto.PrintDetails.Should().BeEquivalentTo(request.PrintDetails);

        var dbBook = await Context.Books
            .Include(x => x.BookGenres)
            .Include(x => x.BookAuthors)
            .SingleAsync(x => x.Id == _existingBook.Id);

        dbBook.Title.Should().Be(request.Title);
        dbBook.Description.Should().Be(request.Description);
        dbBook.CopiesCount.Should().Be(request.CopiesCount);
        dbBook.PublisherId.Should().Be(_secondPublisher.Id);
        dbBook.PrintDetails.Should().BeEquivalentTo(request.PrintDetails);
        dbBook.CreatedAt.Should().BeCloseTo(_existingBook.CreatedAt, TimeSpan.FromMilliseconds(1));
        dbBook.UpdatedAt.Should().NotBeNull();
        dbBook.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(10));
        dbBook.UpdatedAt.Should().BeAfter(dbBook.CreatedAt);

        dbBook.BookGenres.Select(x => x.GenreId).Should().BeEquivalentTo(new[] { _secondGenre.Id, _thirdGenre.Id });
        dbBook.BookAuthors.Select(x => x.AuthorId).Should().BeEquivalentTo(new[] { _secondAuthor.Id, _thirdAuthor.Id });
    }

    [Fact]
    public async Task ShouldNotUpdateBookBecauseBookNotFound()
    {
        // Arrange
        var request = new UpdateBookDto(
            Id: BookId.New().Value,
            Title: "Маруся Чурай. Нове видання",
            Description: "Оновлений опис книги",
            CopiesCount: 3,
            PublisherId: _secondPublisher.Id.Value,
            GenreIds: [_thirdGenre.Id.Value],
            AuthorIds: [_thirdAuthor.Id.Value],
            PrintDetails: null);

        // Act
        var response = await Client.PutAsJsonAsync(_bookRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var dbBook = await Context.Books
            .Include(x => x.BookGenres)
            .Include(x => x.BookAuthors)
            .SingleAsync();

        dbBook.Id.Should().Be(_existingBook.Id);
        dbBook.Title.Should().Be(_existingBook.Title);
        dbBook.Description.Should().Be(_existingBook.Description);
        dbBook.CopiesCount.Should().Be(_existingBook.CopiesCount);
        dbBook.PublisherId.Should().Be(_firstPublisher.Id);
        dbBook.PrintDetails.Should().BeEquivalentTo(_existingBook.PrintDetails);
        dbBook.CreatedAt.Should().BeCloseTo(_existingBook.CreatedAt, TimeSpan.FromMilliseconds(1));
        dbBook.UpdatedAt.Should().BeNull();
        dbBook.BookGenres.Select(x => x.GenreId).Should().BeEquivalentTo(new[] { _firstGenre.Id, _secondGenre.Id });
        dbBook.BookAuthors.Select(x => x.AuthorId).Should().BeEquivalentTo(new[] { _firstAuthor.Id, _secondAuthor.Id });
    }

    [Fact]
    public async Task ShouldNotUpdateBookBecauseGenreNotFound()
    {
        // Arrange
        var request = new UpdateBookDto(
            Id: _existingBook.Id.Value,
            Title: "Маруся Чурай. Нове видання",
            Description: "Оновлений опис книги",
            CopiesCount: 3,
            PublisherId: _secondPublisher.Id.Value,
            GenreIds: [_thirdGenre.Id.Value, GenreId.New().Value],
            AuthorIds: [_thirdAuthor.Id.Value],
            PrintDetails: null);

        // Act
        var response = await Client.PutAsJsonAsync(_bookRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var dbBook = await Context.Books
            .Include(x => x.BookGenres)
            .Include(x => x.BookAuthors)
            .SingleAsync(x => x.Id == _existingBook.Id);

        dbBook.Id.Should().Be(_existingBook.Id);
        dbBook.Title.Should().Be(_existingBook.Title);
        dbBook.Description.Should().Be(_existingBook.Description);
        dbBook.CopiesCount.Should().Be(_existingBook.CopiesCount);
        dbBook.PublisherId.Should().Be(_firstPublisher.Id);
        dbBook.PrintDetails.Should().BeEquivalentTo(_existingBook.PrintDetails);
        dbBook.CreatedAt.Should().BeCloseTo(_existingBook.CreatedAt, TimeSpan.FromMilliseconds(1));
        dbBook.UpdatedAt.Should().BeNull();
        dbBook.BookGenres.Select(x => x.GenreId).Should().BeEquivalentTo(new[] { _firstGenre.Id, _secondGenre.Id });
        dbBook.BookAuthors.Select(x => x.AuthorId).Should().BeEquivalentTo(new[] { _firstAuthor.Id, _secondAuthor.Id });
    }

    [Fact]
    public async Task ShouldNotUpdateBookBecauseTitleAlreadyTaken()
    {
        // Arrange
        await AddNewBook();

        var request = new UpdateBookDto(
            Id: _existingBook.Id.Value,
            Title: _newBook.Title,
            Description: "Оновлений опис книги",
            CopiesCount: 3,
            PublisherId: _secondPublisher.Id.Value,
            GenreIds: [_thirdGenre.Id.Value],
            AuthorIds: [_thirdAuthor.Id.Value],
            PrintDetails: null);

        // Act
        var response = await Client.PutAsJsonAsync(_bookRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbBook = await Context.Books
            .Include(x => x.BookGenres)
            .Include(x => x.BookAuthors)
            .SingleAsync(x => x.Id == _existingBook.Id);

        dbBook.Id.Should().Be(_existingBook.Id);
        dbBook.Title.Should().Be(_existingBook.Title);
        dbBook.Description.Should().Be(_existingBook.Description);
        dbBook.CopiesCount.Should().Be(_existingBook.CopiesCount);
        dbBook.PublisherId.Should().Be(_firstPublisher.Id);
        dbBook.PrintDetails.Should().BeEquivalentTo(_existingBook.PrintDetails);
        dbBook.CreatedAt.Should().BeCloseTo(_existingBook.CreatedAt, TimeSpan.FromMilliseconds(1));
        dbBook.UpdatedAt.Should().BeNull();
        dbBook.BookGenres.Select(x => x.GenreId).Should().BeEquivalentTo(new[] { _firstGenre.Id, _secondGenre.Id });
        dbBook.BookAuthors.Select(x => x.AuthorId).Should().BeEquivalentTo(new[] { _firstAuthor.Id, _secondAuthor.Id });
    }

    [Fact]
    public async Task ShouldNotUpdateBookBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new UpdateBookDto(
            Id: _existingBook.Id.Value,
            Title: "",
            Description: "Оновлений опис книги",
            CopiesCount: 3,
            PublisherId: _secondPublisher.Id.Value,
            GenreIds: [_thirdGenre.Id.Value],
            AuthorIds: [_thirdAuthor.Id.Value],
            PrintDetails: null);

        // Act
        var response = await Client.PutAsJsonAsync(_bookRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dbBook = await Context.Books
            .Include(x => x.BookGenres)
            .Include(x => x.BookAuthors)
            .SingleAsync(x => x.Id == _existingBook.Id);

        dbBook.Id.Should().Be(_existingBook.Id);
        dbBook.Title.Should().Be(_existingBook.Title);
        dbBook.Description.Should().Be(_existingBook.Description);
        dbBook.CopiesCount.Should().Be(_existingBook.CopiesCount);
        dbBook.PublisherId.Should().Be(_firstPublisher.Id);
        dbBook.PrintDetails.Should().BeEquivalentTo(_existingBook.PrintDetails);
        dbBook.CreatedAt.Should().BeCloseTo(_existingBook.CreatedAt, TimeSpan.FromMilliseconds(1));
        dbBook.UpdatedAt.Should().BeNull();
        dbBook.BookGenres.Select(x => x.GenreId).Should().BeEquivalentTo(new[] { _firstGenre.Id, _secondGenre.Id });
        dbBook.BookAuthors.Select(x => x.AuthorId).Should().BeEquivalentTo(new[] { _firstAuthor.Id, _secondAuthor.Id });
    }
    
    [Fact]
    public async Task ShouldDeleteBook()
    {
        // Arrange
        var cover = BookCover.New(BookCoverId.New(), "cover.jpg", _existingBook.Id);
        await Context.BookCovers.AddAsync(cover);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        // Act
        var response = await Client.DeleteAsync($"{_bookRoute}/{_existingBook.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var bookExists = await Context.Books.AnyAsync(x => x.Id == _existingBook.Id);
        var genreLinksExist = await Context.BookGenres.AnyAsync(x => x.BookId == _existingBook.Id);
        var authorLinksExist = await Context.BookAuthors.AnyAsync(x => x.BookId == _existingBook.Id);
        var coversExist = await Context.BookCovers.AnyAsync(x => x.BookId == _existingBook.Id);

        bookExists.Should().BeFalse();
        genreLinksExist.Should().BeFalse();
        authorLinksExist.Should().BeFalse();
        coversExist.Should().BeFalse();

        var genresCount = await Context.Genres.CountAsync();
        var authorsCount = await Context.Authors.CountAsync();
        var publishersCount = await Context.Publishers.CountAsync();

        genresCount.Should().Be(3);
        authorsCount.Should().Be(3);
        publishersCount.Should().Be(2);
    }

    [Fact]
    public async Task ShouldNotDeleteBookBecauseBookNotFound()
    {
        // Act
        var response = await Client.DeleteAsync($"{_bookRoute}/{BookId.New()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var dbBook = await Context.Books
            .Include(x => x.BookGenres)
            .Include(x => x.BookAuthors)
            .SingleAsync();

        dbBook.Id.Should().Be(_existingBook.Id);
        dbBook.BookGenres.Select(x => x.GenreId).Should().BeEquivalentTo(new[] { _firstGenre.Id, _secondGenre.Id });
        dbBook.BookAuthors.Select(x => x.AuthorId).Should().BeEquivalentTo(new[] { _firstAuthor.Id, _secondAuthor.Id });
    }
    
     [Fact]
    public async Task ShouldGetAllBooks()
    {
        // Arrange
        await AddNewBook();

        // Act
        var response = await Client.GetAsync(_bookRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var books = await response.Content.ReadFromJsonAsync<List<BookDto>>();
        books.Should().NotBeNull();
        books!.Select(x => x.Id).Should().BeEquivalentTo(new[] { _existingBook.Id.Value, _newBook.Id.Value });

        var existingDto = books.Single(x => x.Id == _existingBook.Id.Value);
        existingDto.Title.Should().Be(_existingBook.Title);
        existingDto.IsAvailable.Should().BeFalse();
        existingDto.Publisher!.Id.Should().Be(_firstPublisher.Id.Value);
        existingDto.Genres.Select(x => x.Id).Should().BeEquivalentTo(new[] { _firstGenre.Id.Value, _secondGenre.Id.Value });
        existingDto.Authors.Select(x => x.Id).Should().BeEquivalentTo(new[] { _firstAuthor.Id.Value, _secondAuthor.Id.Value });

        var newDto = books.Single(x => x.Id == _newBook.Id.Value);
        newDto.Title.Should().Be(_newBook.Title);
        newDto.IsAvailable.Should().BeTrue();
        newDto.Publisher!.Id.Should().Be(_secondPublisher.Id.Value);
        newDto.Genres.Select(x => x.Id).Should().BeEquivalentTo(new[] { _secondGenre.Id.Value, _thirdGenre.Id.Value });
        newDto.Authors.Select(x => x.Id).Should().BeEquivalentTo(new[] { _firstAuthor.Id.Value });
    }
    
    [Fact]
    public async Task ShouldUploadBookCover()
    {
        // Arrange
        var bytes = new byte[] { 1, 2, 3, 4, 5 };
        using var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(bytes);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
        content.Add(fileContent, "file", "cover.jpg");

        // Act
        var response = await Client.PostAsync($"{_bookRoute}/{_existingBook.Id}/images", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var dbCover = await Context.BookCovers.SingleAsync();
        dbCover.BookId.Should().Be(_existingBook.Id);
        dbCover.OriginalName.Should().Be("cover.jpg");
        dbCover.UploadedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(10));

        var path = $"{_existingBook.Id}/{dbCover.Id}.jpg";
        FileStorage.Files.Should().ContainSingle();
        FileStorage.Files.Should().ContainKey(path);
        FileStorage.Files[path].Should().Equal(bytes);
    }

    [Fact]
    public async Task ShouldNotUploadBookCoverBecauseBookNotFound()
    {
        // Arrange
        using var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent([1, 2, 3]);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
        content.Add(fileContent, "file", "cover.jpg");

        // Act
        var response = await Client.PostAsync($"{_bookRoute}/{BookId.New()}/images", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var coversExist = await Context.BookCovers.AnyAsync();
        coversExist.Should().BeFalse();
        FileStorage.Files.Should().BeEmpty();
    }

    [Fact]
    public async Task ShouldNotUploadBookCoverBecauseFileIsInvalid()
    {
        // Arrange
        using var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent([1, 2, 3]);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("text/plain");
        content.Add(fileContent, "file", "cover.txt");

        // Act
        var response = await Client.PostAsync($"{_bookRoute}/{_existingBook.Id}/images", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var coversExist = await Context.BookCovers.AnyAsync();
        coversExist.Should().BeFalse();
        FileStorage.Files.Should().BeEmpty();
    }

    [Fact]
    public async Task ShouldGetBookById()
    {
        // Arrange
        await AddNewBook();

        // Act
        var response = await Client.GetAsync($"{_bookRoute}/{_newBook.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var bookDto = await response.Content.ReadFromJsonAsync<BookDto>();
        bookDto.Should().NotBeNull();
        bookDto!.Id.Should().Be(_newBook.Id.Value);
        bookDto.Title.Should().Be(_newBook.Title);
        bookDto.Description.Should().Be(_newBook.Description);
        bookDto.CopiesCount.Should().Be(_newBook.CopiesCount);
        bookDto.IsAvailable.Should().BeTrue();
        bookDto.Publisher!.Id.Should().Be(_secondPublisher.Id.Value);
        bookDto.Genres.Select(x => x.Id).Should().BeEquivalentTo(new[] { _secondGenre.Id.Value, _thirdGenre.Id.Value });
        bookDto.Authors.Select(x => x.Id).Should().BeEquivalentTo(new[] { _firstAuthor.Id.Value });
        bookDto.PrintDetails.Should().BeEquivalentTo(_newBook.PrintDetails);
        bookDto.Covers.Should().BeEmpty();
        bookDto.CreatedAt.Should().BeCloseTo(_newBook.CreatedAt, TimeSpan.FromMilliseconds(1));
        bookDto.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotGetBookBecauseBookNotFound()
    {
        // Act
        var response = await Client.GetAsync($"{_bookRoute}/{BookId.New()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    
    private async Task AddNewBook()
    {
        await Context.Books.AddAsync(_newBook);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task InitializeAsync()
    {
        await Context.Publishers.AddRangeAsync(_firstPublisher, _secondPublisher);
        await Context.Genres.AddRangeAsync(_firstGenre, _secondGenre, _thirdGenre);
        await Context.Authors.AddRangeAsync(_firstAuthor, _secondAuthor, _thirdAuthor);
        await Context.Books.AddAsync(_existingBook);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        await ClearDatabase();
    }

}