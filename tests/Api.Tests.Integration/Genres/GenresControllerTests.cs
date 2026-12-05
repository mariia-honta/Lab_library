using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Genres;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Authors;
using Tests.Data.Books;
using Tests.Data.Genres;
using Tests.Data.Publishers;
using Xunit;
using Xunit.Abstractions;

namespace Api.Tests.Integration.Genres;

public class GenresControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly Genre _firstTestGenre;
    private readonly Genre _secondTestGenre;
    private readonly Genre _thirdTestGenre;

    private readonly string _genreRoute;

    public GenresControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstTestGenre = GenresTestData.FirstTestGenre();
        _secondTestGenre = GenresTestData.SecondTestGenre();
        _thirdTestGenre = GenresTestData.ThirdTestGenre();
        _genreRoute = "genres";
    }
    
    [Fact]
    public async Task ShouldCreateGenre()
    {
        // Arrange
        var request = new CreateGenreDto(_firstTestGenre.Name);

        // Act
        var response = await Client.PostAsJsonAsync(_genreRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseDto = await response.Content.ReadFromJsonAsync<GenreDto>();
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().NotBeEmpty();
        responseDto.Name.Should().Be(_firstTestGenre.Name);
        responseDto.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(10));
        responseDto.UpdatedAt.Should().BeNull();

        var dbGenre = await Context.Genres.FirstOrDefaultAsync(x => x.Id == new GenreId(responseDto.Id));
        dbGenre.Should().NotBeNull();
        dbGenre!.Name.Should().Be(_firstTestGenre.Name);
        dbGenre.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(10));
        dbGenre.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotCreateGenreBecauseNameAlreadyTaken()
    {
        // Arrange
        var request = new CreateGenreDto(_secondTestGenre.Name);

        // Act
        var response = await Client.PostAsJsonAsync(_genreRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbGenre = await Context.Genres.SingleAsync(x => x.Name == _secondTestGenre.Name);
        dbGenre.Id.Should().Be(_secondTestGenre.Id);
    }

    [Fact]
    public async Task ShouldNotCreateGenreBecauseNameAlreadyTakenIgnoringCase()
    {
        // Arrange
        var request = new CreateGenreDto(_secondTestGenre.Name.ToUpper());

        // Act
        var response = await Client.PostAsJsonAsync(_genreRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbGenre = await Context.Genres.SingleAsync();
        dbGenre.Id.Should().Be(_secondTestGenre.Id);
        dbGenre.Name.Should().Be(_secondTestGenre.Name);
    }

    [Fact]
    public async Task ShouldNotCreateGenreBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new CreateGenreDto("");
        
        // Act
        var response = await Client.PostAsJsonAsync(_genreRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dbGenre = await Context.Genres.SingleAsync();
        dbGenre.Id.Should().Be(_secondTestGenre.Id);
        dbGenre.Name.Should().Be(_secondTestGenre.Name);
    }
    
    [Fact]
    public async Task ShouldUpdateGenre()
    {
        // Arrange
        var request = new UpdateGenreDto(_secondTestGenre.Id.Value, _thirdTestGenre.Name);

        // Act
        var response = await Client.PutAsJsonAsync(_genreRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseDto = await response.Content.ReadFromJsonAsync<GenreDto>();
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().Be(_secondTestGenre.Id.Value);
        responseDto.Name.Should().Be(_thirdTestGenre.Name);

        var dbGenre = await Context.Genres.SingleAsync(x => x.Id == _secondTestGenre.Id);
        dbGenre.Name.Should().Be(_thirdTestGenre.Name);
        dbGenre.CreatedAt.Should().BeCloseTo(_secondTestGenre.CreatedAt, TimeSpan.FromMilliseconds(1));
        dbGenre.UpdatedAt.Should().NotBeNull();
        dbGenre.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(10));
        dbGenre.UpdatedAt.Should().BeAfter(dbGenre.CreatedAt);
    }

    [Fact]
    public async Task ShouldUpdateGenreWithSameName()
    {
        // Arrange
        var request = new UpdateGenreDto(_secondTestGenre.Id.Value, _secondTestGenre.Name);

        // Act
        var response = await Client.PutAsJsonAsync(_genreRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var dbGenre = await Context.Genres.SingleAsync(x => x.Id == _secondTestGenre.Id);
        dbGenre.Name.Should().Be(_secondTestGenre.Name);
        dbGenre.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task ShouldNotUpdateGenreBecauseNameAlreadyTaken()
    {
        // Arrange
        await AddFirstAndThirdGenres();
        var request = new UpdateGenreDto(_secondTestGenre.Id.Value, _firstTestGenre.Name);

        // Act
        var response = await Client.PutAsJsonAsync(_genreRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbGenre = await Context.Genres.SingleAsync(x => x.Id == _secondTestGenre.Id);
        dbGenre.Name.Should().Be(_secondTestGenre.Name);
        dbGenre.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotUpdateGenreBecauseGenreNotFound()
    {
        // Arrange
        var request = new UpdateGenreDto(GenreId.New().Value, _thirdTestGenre.Name);

        // Act
        var response = await Client.PutAsJsonAsync(_genreRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        
        var dbGenre = await Context.Genres.SingleAsync();
        dbGenre.Id.Should().Be(_secondTestGenre.Id);
        dbGenre.Name.Should().Be(_secondTestGenre.Name);
        dbGenre.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotUpdateGenreBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new UpdateGenreDto(_secondTestGenre.Id.Value, "");

        // Act
        var response = await Client.PutAsJsonAsync(_genreRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dbGenre = await Context.Genres.SingleAsync(x => x.Id == _secondTestGenre.Id);
        dbGenre.Name.Should().Be(_secondTestGenre.Name);
        dbGenre.UpdatedAt.Should().BeNull();
    }
    
    [Fact]
    public async Task ShouldDeleteGenre()
    {
        // Act
        var response = await Client.DeleteAsync($"{_genreRoute}/{_secondTestGenre.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var dbGenre = await Context.Genres.FirstOrDefaultAsync(x => x.Id == _secondTestGenre.Id);
        dbGenre.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotDeleteGenreBecauseGenreNotFound()
    {
        // Act
        var response = await Client.DeleteAsync($"{_genreRoute}/{GenreId.New()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var dbGenre = await Context.Genres.FirstOrDefaultAsync(x => x.Id == _secondTestGenre.Id);
        dbGenre.Should().NotBeNull();
    }
    
    [Fact]
    public async Task ShouldGetGenreById()
    {
        // Act
        var response = await Client.GetAsync($"{_genreRoute}/{_secondTestGenre.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var genreDto = await response.Content.ReadFromJsonAsync<GenreDto>();
        genreDto.Should().NotBeNull();
        genreDto!.Id.Should().Be(_secondTestGenre.Id.Value);
        genreDto.Name.Should().Be(_secondTestGenre.Name);
        genreDto.CreatedAt.Should().BeCloseTo(_secondTestGenre.CreatedAt, TimeSpan.FromMilliseconds(1));
        genreDto.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotGetGenreBecauseGenreNotFound()
    {
        // Act
        var response = await Client.GetAsync($"{_genreRoute}/{GenreId.New()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldGetAllGenres()
    {
        // Arrange
        await AddFirstAndThirdGenres();

        // Act
        var response = await Client.GetAsync(_genreRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var genres = await response.Content.ReadFromJsonAsync<List<GenreDto>>();
        genres.Should().NotBeNull();
        genres!.Select(x => new { x.Id, x.Name }).Should().BeEquivalentTo(new[]
        {
            new { Id = _firstTestGenre.Id.Value,  _firstTestGenre.Name },
            new { Id = _secondTestGenre.Id.Value, _secondTestGenre.Name },
            new { Id = _thirdTestGenre.Id.Value,  _thirdTestGenre.Name }
        });
    }
    
    [Fact]
    public async Task ShouldNotDeleteGenreBecauseItHasBooks()
    {
        // Arrange
        var publisher = PublishersTestData.FirstTestPublisher();
        var author = AuthorsTestData.FirstTestAuthor();
        var book = BooksTestData.FirstTestBook(publisher.Id, [_secondTestGenre.Id], [author.Id]);

        await Context.Publishers.AddAsync(publisher);
        await Context.Authors.AddAsync(author);
        await Context.Books.AddAsync(book);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        // Act
        var response = await Client.DeleteAsync($"{_genreRoute}/{_secondTestGenre.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbGenre = await Context.Genres.FirstOrDefaultAsync(x => x.Id == _secondTestGenre.Id);
        dbGenre.Should().NotBeNull();

        var linkExists = await Context.BookGenres
            .AnyAsync(x => x.GenreId == _secondTestGenre.Id && x.BookId == book.Id);
        linkExists.Should().BeTrue();
    }
    
    private async Task AddFirstAndThirdGenres()
    {
        await Context.Genres.AddRangeAsync(_firstTestGenre, _thirdTestGenre);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }
    
    public async Task InitializeAsync()
    {
        await Context.Genres.AddAsync(_secondTestGenre);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        await ClearDatabase();
    }

}
    