using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Authors;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Authors;
using Tests.Data.Books;
using Tests.Data.Genres;
using Tests.Data.Publishers;
using Xunit;

namespace Api.Tests.Integration.Authors;

public class AuthorsControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly Author _firstTestAuthor;
    private readonly Author _secondTestAuthor;
    private readonly Author _thirdTestAuthor;

    private readonly string _authorRoute;

    public AuthorsControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstTestAuthor = AuthorsTestData.FirstTestAuthor();
        _secondTestAuthor = AuthorsTestData.SecondTestAuthor();
        _thirdTestAuthor = AuthorsTestData.ThirdTestAuthor();
        _authorRoute = "authors";
    }

    [Fact]
    public async Task ShouldCreateAuthor()
    {
        // Arrange
        var request = new CreateAuthorDto(
            _firstTestAuthor.FullName, _firstTestAuthor.Country, _firstTestAuthor.BirthYear);

        // Act
        var response = await Client.PostAsJsonAsync(_authorRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseDto = await response.Content.ReadFromJsonAsync<AuthorDto>();
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().NotBeEmpty();
        responseDto.FullName.Should().Be(_firstTestAuthor.FullName);
        responseDto.Country.Should().Be(_firstTestAuthor.Country);
        responseDto.BirthYear.Should().Be(_firstTestAuthor.BirthYear);
        responseDto.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(10));
        responseDto.UpdatedAt.Should().BeNull();

        var dbAuthor = await Context.Authors.SingleAsync(x => x.Id == new AuthorId(responseDto.Id));
        dbAuthor.FullName.Should().Be(_firstTestAuthor.FullName);
        dbAuthor.Country.Should().Be(_firstTestAuthor.Country);
        dbAuthor.BirthYear.Should().Be(_firstTestAuthor.BirthYear);
        dbAuthor.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(10));
        dbAuthor.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public async Task ShouldCreateAuthorWithoutOptionalFields()
    {
        // Arrange
        var request = new CreateAuthorDto(_firstTestAuthor.FullName, null, null);

        // Act
        var response = await Client.PostAsJsonAsync(_authorRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseDto = await response.Content.ReadFromJsonAsync<AuthorDto>();
        responseDto.Should().NotBeNull();
        responseDto!.FullName.Should().Be(_firstTestAuthor.FullName);
        responseDto.Country.Should().BeNull();
        responseDto.BirthYear.Should().BeNull();

        var dbAuthor = await Context.Authors.SingleAsync(x => x.Id == new AuthorId(responseDto.Id));
        dbAuthor.FullName.Should().Be(_firstTestAuthor.FullName);
        dbAuthor.Country.Should().BeNull();
        dbAuthor.BirthYear.Should().BeNull();
    }

    [Fact]
    public async Task ShouldCreateAuthorWithEmptyCountryAsNull()
    {
        // Arrange
        var request = new CreateAuthorDto(_firstTestAuthor.FullName, "   ", _firstTestAuthor.BirthYear);

        // Act
        var response = await Client.PostAsJsonAsync(_authorRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseDto = await response.Content.ReadFromJsonAsync<AuthorDto>();
        responseDto.Should().NotBeNull();
        responseDto!.Country.Should().BeNull();

        var dbAuthor = await Context.Authors.SingleAsync(x => x.Id == new AuthorId(responseDto.Id));
        dbAuthor.Country.Should().BeNull();
    }

    [Fact]
    public async Task ShouldCreateAuthorWithSameFullName()
    {
        // Arrange
        var request = new CreateAuthorDto(
            _secondTestAuthor.FullName, _thirdTestAuthor.Country, _thirdTestAuthor.BirthYear);

        // Act
        var response = await Client.PostAsJsonAsync(_authorRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseDto = await response.Content.ReadFromJsonAsync<AuthorDto>();
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().NotBeEmpty();
        responseDto.Id.Should().NotBe(_secondTestAuthor.Id.Value);
        responseDto.FullName.Should().Be(_secondTestAuthor.FullName);
        responseDto.Country.Should().Be(_thirdTestAuthor.Country);
        responseDto.BirthYear.Should().Be(_thirdTestAuthor.BirthYear);

        var dbAuthors = await Context.Authors
            .Where(x => x.FullName == _secondTestAuthor.FullName)
            .ToListAsync();
        dbAuthors.Select(x => x.Id).Should().BeEquivalentTo(new[]
        {
            _secondTestAuthor.Id,
            new AuthorId(responseDto.Id)
        });
    }

    [Fact]
    public async Task ShouldNotCreateAuthorBecauseFullNameIsInvalid()
    {
        // Arrange
        var request = new CreateAuthorDto("", null, null);

        // Act
        var response = await Client.PostAsJsonAsync(_authorRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dbAuthor = await Context.Authors.SingleAsync();
        dbAuthor.Id.Should().Be(_secondTestAuthor.Id);
    }

    [Fact]
    public async Task ShouldNotCreateAuthorBecauseBirthYearIsInFuture()
    {
        // Arrange
        var request = new CreateAuthorDto(_firstTestAuthor.FullName, null, DateTime.UtcNow.Year + 1);

        // Act
        var response = await Client.PostAsJsonAsync(_authorRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dbAuthor = await Context.Authors.SingleAsync();
        dbAuthor.Id.Should().Be(_secondTestAuthor.Id);
    }

    [Fact]
    public async Task ShouldUpdateAuthor()
    {
        // Arrange
        var request = new UpdateAuthorDto(
            _secondTestAuthor.Id.Value,
            _thirdTestAuthor.FullName,
            _thirdTestAuthor.Country,
            _thirdTestAuthor.BirthYear);

        // Act
        var response = await Client.PutAsJsonAsync(_authorRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseDto = await response.Content.ReadFromJsonAsync<AuthorDto>();
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().Be(_secondTestAuthor.Id.Value);
        responseDto.FullName.Should().Be(_thirdTestAuthor.FullName);
        responseDto.Country.Should().Be(_thirdTestAuthor.Country);
        responseDto.BirthYear.Should().Be(_thirdTestAuthor.BirthYear);

        var dbAuthor = await Context.Authors.SingleAsync(x => x.Id == _secondTestAuthor.Id);
        dbAuthor.FullName.Should().Be(_thirdTestAuthor.FullName);
        dbAuthor.Country.Should().Be(_thirdTestAuthor.Country);
        dbAuthor.BirthYear.Should().Be(_thirdTestAuthor.BirthYear);
        dbAuthor.CreatedAt.Should().BeCloseTo(_secondTestAuthor.CreatedAt, TimeSpan.FromMilliseconds(1));
        dbAuthor.UpdatedAt.Should().NotBeNull();
        dbAuthor.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(10));
        dbAuthor.UpdatedAt.Should().BeAfter(dbAuthor.CreatedAt);
    }

    [Fact]
    public async Task ShouldUpdateAuthorAndClearOptionalFields()
    {
        // Arrange
        var request = new UpdateAuthorDto(_secondTestAuthor.Id.Value, _secondTestAuthor.FullName, null, null);

        // Act
        var response = await Client.PutAsJsonAsync(_authorRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var dbAuthor = await Context.Authors.SingleAsync(x => x.Id == _secondTestAuthor.Id);
        dbAuthor.FullName.Should().Be(_secondTestAuthor.FullName);
        dbAuthor.Country.Should().BeNull();
        dbAuthor.BirthYear.Should().BeNull();
        dbAuthor.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task ShouldNotUpdateAuthorBecauseAuthorNotFound()
    {
        // Arrange
        var request = new UpdateAuthorDto(
            AuthorId.New().Value, _thirdTestAuthor.FullName, _thirdTestAuthor.Country, _thirdTestAuthor.BirthYear);

        // Act
        var response = await Client.PutAsJsonAsync(_authorRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var dbAuthor = await Context.Authors.SingleAsync();
        dbAuthor.Id.Should().Be(_secondTestAuthor.Id);
        dbAuthor.FullName.Should().Be(_secondTestAuthor.FullName);
        dbAuthor.Country.Should().Be(_secondTestAuthor.Country);
        dbAuthor.BirthYear.Should().Be(_secondTestAuthor.BirthYear);
        dbAuthor.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotUpdateAuthorBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new UpdateAuthorDto(_secondTestAuthor.Id.Value, "", null, DateTime.UtcNow.Year + 1);

        // Act
        var response = await Client.PutAsJsonAsync(_authorRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dbAuthor = await Context.Authors.SingleAsync(x => x.Id == _secondTestAuthor.Id);
        dbAuthor.FullName.Should().Be(_secondTestAuthor.FullName);
        dbAuthor.Country.Should().Be(_secondTestAuthor.Country);
        dbAuthor.BirthYear.Should().Be(_secondTestAuthor.BirthYear);
        dbAuthor.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public async Task ShouldDeleteAuthor()
    {
        // Act
        var response = await Client.DeleteAsync($"{_authorRoute}/{_secondTestAuthor.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var dbAuthor = await Context.Authors.FirstOrDefaultAsync(x => x.Id == _secondTestAuthor.Id);
        dbAuthor.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotDeleteAuthorBecauseAuthorNotFound()
    {
        // Act
        var response = await Client.DeleteAsync($"{_authorRoute}/{AuthorId.New()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var dbAuthor = await Context.Authors.FirstOrDefaultAsync(x => x.Id == _secondTestAuthor.Id);
        dbAuthor.Should().NotBeNull();
    }

    [Fact]
    public async Task ShouldNotDeleteAuthorBecauseItHasBooks()
    {
        // Arrange
        var publisher = PublishersTestData.FirstTestPublisher();
        var genre = GenresTestData.FirstTestGenre();
        var book = BooksTestData.FirstTestBook(publisher.Id, [genre.Id], [_secondTestAuthor.Id]);

        await Context.Publishers.AddAsync(publisher);
        await Context.Genres.AddAsync(genre);
        await Context.Books.AddAsync(book);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        // Act
        var response = await Client.DeleteAsync($"{_authorRoute}/{_secondTestAuthor.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbAuthor = await Context.Authors.FirstOrDefaultAsync(x => x.Id == _secondTestAuthor.Id);
        dbAuthor.Should().NotBeNull();

        var linkExists = await Context.BookAuthors
            .AnyAsync(x => x.AuthorId == _secondTestAuthor.Id && x.BookId == book.Id);
        linkExists.Should().BeTrue();
    }

    [Fact]
    public async Task ShouldGetAuthorById()
    {
        // Act
        var response = await Client.GetAsync($"{_authorRoute}/{_secondTestAuthor.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var authorDto = await response.Content.ReadFromJsonAsync<AuthorDto>();
        authorDto.Should().NotBeNull();
        authorDto!.Id.Should().Be(_secondTestAuthor.Id.Value);
        authorDto.FullName.Should().Be(_secondTestAuthor.FullName);
        authorDto.Country.Should().Be(_secondTestAuthor.Country);
        authorDto.BirthYear.Should().Be(_secondTestAuthor.BirthYear);
        authorDto.CreatedAt.Should().BeCloseTo(_secondTestAuthor.CreatedAt, TimeSpan.FromMilliseconds(1));
        authorDto.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotGetAuthorBecauseAuthorNotFound()
    {
        // Act
        var response = await Client.GetAsync($"{_authorRoute}/{AuthorId.New()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldGetAllAuthors()
    {
        // Arrange
        await AddFirstAndThirdAuthors();

        // Act
        var response = await Client.GetAsync(_authorRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var authors = await response.Content.ReadFromJsonAsync<List<AuthorDto>>();
        authors.Should().NotBeNull();
        authors!.Select(x => new { x.Id, x.FullName, x.Country, x.BirthYear }).Should().BeEquivalentTo(new[]
        {
            new { Id = _firstTestAuthor.Id.Value,  _firstTestAuthor.FullName,  _firstTestAuthor.Country,  _firstTestAuthor.BirthYear },
            new { Id = _secondTestAuthor.Id.Value, _secondTestAuthor.FullName, _secondTestAuthor.Country, _secondTestAuthor.BirthYear },
            new { Id = _thirdTestAuthor.Id.Value,  _thirdTestAuthor.FullName,  _thirdTestAuthor.Country,  _thirdTestAuthor.BirthYear }
        });
    }

    private async Task AddFirstAndThirdAuthors()
    {
        await Context.Authors.AddRangeAsync(_firstTestAuthor, _thirdTestAuthor);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task InitializeAsync()
    {
        await Context.Authors.AddAsync(_secondTestAuthor);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        await ClearDatabase();
    }
}