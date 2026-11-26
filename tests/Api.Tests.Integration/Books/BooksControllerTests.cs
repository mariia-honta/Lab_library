using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Api.Dtos;
using Domain.Books;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Books;
using Xunit;

namespace Api.Tests.Integration.Books;

public class BooksControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly Book _firstTestBook;
    private readonly Book _secondTestBook;
    private readonly Book _thirdTestBook;

    private readonly string _createBookRoute;
    private readonly string _updateBookRoute;

    public BooksControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstTestBook = BooksTestData.FirstTestBook();
        _secondTestBook = BooksTestData.SecondTestBook();
        _thirdTestBook = BooksTestData.ThirdTestBook();

        _createBookRoute = "books";
        _updateBookRoute = $"books/{_secondTestBook.Id}";
    }

    [Fact]
    public async Task ShouldCreateBook()
    {
        // Arrange
        var request = new CreateBookDto(
            Title: _firstTestBook.Title,
            Author: _firstTestBook.Author,
            PublishedYear: _firstTestBook.PublishedYear,
            Genre: _firstTestBook.Genre,
            Isbn: _firstTestBook.Isbn,
            IsAvailable: _firstTestBook.IsAvailable);

        // Act
        var response = await Client.PostAsJsonAsync(_createBookRoute, request, JsonOptions);

        // Assert
        response.IsSuccessStatusCode.Should().BeTrue();

        var responseDto = await response.Content.ReadFromJsonAsync<BookDto>(JsonOptions);
        responseDto.Should().NotBeNull();

        var dbBook = await Context.Books.FirstOrDefaultAsync(x => x.Id == new BookId(responseDto!.Id));

        dbBook.Should().NotBeNull();
        dbBook!.Title.Should().Be(_firstTestBook.Title);
        dbBook.Author.Should().Be(_firstTestBook.Author);
        dbBook.PublishedYear.Should().Be(_firstTestBook.PublishedYear);
        dbBook.Genre.Should().Be(_firstTestBook.Genre);
        dbBook.Isbn.Should().Be(_firstTestBook.Isbn);
        dbBook.IsAvailable.Should().Be(_firstTestBook.IsAvailable);
    }
    
    [Fact]
    public async Task ShouldNotCreateBookBecauseIsbnAlreadyTaken()
    {
        var request = new CreateBookDto(
            Title: _firstTestBook.Title,
            Author: _firstTestBook.Author,
            PublishedYear: _firstTestBook.PublishedYear,
            Genre: _firstTestBook.Genre,
            Isbn: _secondTestBook.Isbn,
            IsAvailable: _firstTestBook.IsAvailable);

        var response = await Client.PostAsJsonAsync(_createBookRoute, request, JsonOptions);

        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbBook = await Context.Books.SingleAsync(x => x.Isbn == _secondTestBook.Isbn);
        dbBook.Id.Should().Be(_secondTestBook.Id);
    }
    
    [Fact]
    public async Task ShouldNotCreateBookBecauseRequestIsInvalid()
    {
        var request = new CreateBookDto(
            Title: "",
            Author: "",
            PublishedYear: -1,
            Genre: _firstTestBook.Genre,
            Isbn: "123",
            IsAvailable: true);

        var response = await Client.PostAsJsonAsync(_createBookRoute, request, JsonOptions);
        
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var booksCount = await Context.Books.CountAsync();
        booksCount.Should().Be(1);
    }
    
    [Fact]
    public async Task ShouldUpdateBook()
    {
        var request = new UpdateBookDto(
            Title: _thirdTestBook.Title,
            Author: _thirdTestBook.Author,
            PublishedYear: _thirdTestBook.PublishedYear,
            Genre: _thirdTestBook.Genre,
            Isbn: _thirdTestBook.Isbn,
            IsAvailable: _thirdTestBook.IsAvailable);
        
        var response = await Client.PutAsJsonAsync(_updateBookRoute, request, JsonOptions);
        
        response.IsSuccessStatusCode.Should().BeTrue();

        var responseDto = await response.Content.ReadFromJsonAsync<BookDto>(JsonOptions);
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().Be(_secondTestBook.Id.Value);

        var dbBook = await Context.Books.FirstOrDefaultAsync(x => x.Id == _secondTestBook.Id);

        dbBook.Should().NotBeNull();
        dbBook!.Title.Should().Be(_thirdTestBook.Title);
        dbBook.Author.Should().Be(_thirdTestBook.Author);
        dbBook.PublishedYear.Should().Be(_thirdTestBook.PublishedYear);
        dbBook.Genre.Should().Be(_thirdTestBook.Genre);
        dbBook.Isbn.Should().Be(_thirdTestBook.Isbn);
        dbBook.IsAvailable.Should().Be(_thirdTestBook.IsAvailable);
    }
    
    [Fact]
    public async Task ShouldNotUpdateBookBecauseIsbnAlreadyTaken()
    {
        await Context.Books.AddAsync(_firstTestBook);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        var request = new UpdateBookDto(
            Title: _thirdTestBook.Title,
            Author: _thirdTestBook.Author,
            PublishedYear: _thirdTestBook.PublishedYear,
            Genre: _thirdTestBook.Genre,
            Isbn: _firstTestBook.Isbn,
            IsAvailable: _thirdTestBook.IsAvailable);
        
        var response = await Client.PutAsJsonAsync(_updateBookRoute, request, JsonOptions);
        
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbSecondBook = await Context.Books.SingleAsync(x => x.Id == _secondTestBook.Id);
        dbSecondBook.Title.Should().Be(_secondTestBook.Title);
        dbSecondBook.Isbn.Should().Be(_secondTestBook.Isbn);

        var dbFirstBook = await Context.Books.SingleAsync(x => x.Id == _firstTestBook.Id);
        dbFirstBook.Isbn.Should().Be(_firstTestBook.Isbn);
    }
    
    [Fact]
    public async Task ShouldNotUpdateBookBecauseBookNotFound()
    {
        var request = new UpdateBookDto(
            Title: _thirdTestBook.Title,
            Author: _thirdTestBook.Author,
            PublishedYear: _thirdTestBook.PublishedYear,
            Genre: _thirdTestBook.Genre,
            Isbn: _thirdTestBook.Isbn,
            IsAvailable: _thirdTestBook.IsAvailable);

        var response = await Client.PutAsJsonAsync($"books/{BookId.New()}", request, JsonOptions);
        
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
    
    [Fact]
    public async Task ShouldDeleteBook()
    {
        var route = $"books/{_secondTestBook.Id}";

        var response = await Client.DeleteAsync(route);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var dbBook = await Context.Books.FirstOrDefaultAsync(x => x.Id == _secondTestBook.Id);
        dbBook.Should().BeNull();
    }
    
    [Fact]
    public async Task ShouldNotDeleteBookBecauseBookNotFound()
    {
        var route = $"books/{BookId.New()}";

        var response = await Client.DeleteAsync(route);
    
        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var dbBook = await Context.Books.FirstOrDefaultAsync(x => x.Id == _secondTestBook.Id);
        dbBook.Should().NotBeNull();
    }
    [Fact]
    public async Task ShouldGetAllBooksWithoutFilters()
    {
        await AddFirstAndThirdBooks();
        
        var response = await Client.GetAsync("books");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var books = await response.Content.ReadFromJsonAsync<List<BookDto>>(JsonOptions);
        books.Should().NotBeNull();
        books!.Should().HaveCount(3);
    }
    [Theory]
    [InlineData("First")]
    [InlineData("first")]
    public async Task ShouldFilterBooksByAuthorIgnoringCase(string author)
    {
        await AddFirstAndThirdBooks();
        
        var response = await Client.GetAsync($"books?author={author}");
        
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var books = await response.Content.ReadFromJsonAsync<List<BookDto>>(JsonOptions);
        books.Should().NotBeNull();
        books!.Should().HaveCount(1);
        books[0].Id.Should().Be(_firstTestBook.Id.Value);
    }
    [Fact]
    public async Task ShouldFilterBooksByGenre()
    {
        await AddFirstAndThirdBooks();

        var response = await Client.GetAsync("books?genre=History");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var books = await response.Content.ReadFromJsonAsync<List<BookDto>>(JsonOptions);
        books.Should().NotBeNull();
        books!.Should().HaveCount(1);
        books[0].Id.Should().Be(_thirdTestBook.Id.Value);
    }
    [Fact]
    public async Task ShouldFilterBooksByAvailability()
    {
        await AddFirstAndThirdBooks();

        var response = await Client.GetAsync("books?isAvailable=false");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var books = await response.Content.ReadFromJsonAsync<List<BookDto>>(JsonOptions);
        books.Should().NotBeNull();
        books!.Should().HaveCount(1);
        books[0].Id.Should().Be(_thirdTestBook.Id.Value);
    }
    
    [Fact]
    public async Task ShouldFilterBooksByGenreAndAvailability()
    {
        await AddFirstAndThirdBooks();

        var response = await Client.GetAsync("books?genre=Fiction&isAvailable=true");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var books = await response.Content.ReadFromJsonAsync<List<BookDto>>(JsonOptions);
        books.Should().NotBeNull();
        books!.Should().HaveCount(1);
        books[0].Id.Should().Be(_firstTestBook.Id.Value);
    }
    
    [Fact]
    public async Task ShouldReturnEmptyListWhenNoBooksMatchFilter()
    {
        await AddFirstAndThirdBooks();

        var response = await Client.GetAsync("books?author=Nobody");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var books = await response.Content.ReadFromJsonAsync<List<BookDto>>(JsonOptions);
        books.Should().NotBeNull();
        books!.Should().BeEmpty();
    }
    
    [Fact]
    public async Task ShouldNotGetBooksBecauseGenreIsInvalid()
    {
        var response = await Client.GetAsync("books?genre=Poetry");

        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
    
    [Fact]
    public async Task ShouldNotGetBooksBecauseIsAvailableIsInvalid()
    {
        var response = await Client.GetAsync("books?isAvailable=maybe");

        response.IsSuccessStatusCode.Should().BeFalse();
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
    private async Task AddFirstAndThirdBooks()
    {
        await Context.Books.AddRangeAsync(_firstTestBook, _thirdTestBook);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task InitializeAsync()
    {
        await Context.Books.AddAsync(_secondTestBook);

        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        Context.Books.RemoveRange(Context.Books);

        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
}