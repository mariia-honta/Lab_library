using System.Net;
using System.Net.Http.Json;
using Api.Dtos;
using Domain.Publishers;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Tests.Common;
using Tests.Data.Authors;
using Tests.Data.Books;
using Tests.Data.Genres;
using Tests.Data.Publishers;
using Xunit;

namespace Api.Tests.Integration.Publishers;

public class PublishersControllerTests : BaseIntegrationTest, IAsyncLifetime
{
    private readonly Publisher _firstTestPublisher;
    private readonly Publisher _secondTestPublisher;
    private readonly Publisher _thirdTestPublisher;

    private readonly string _publisherRoute;

    public PublishersControllerTests(IntegrationTestWebFactory factory) : base(factory)
    {
        _firstTestPublisher = PublishersTestData.FirstTestPublisher();
        _secondTestPublisher = PublishersTestData.SecondTestPublisher();
        _thirdTestPublisher = PublishersTestData.ThirdTestPublisher();
        _publisherRoute = "publishers";
    }

    [Fact]
    public async Task ShouldCreatePublisher()
    {
        // Arrange
        var request = new CreatePublisherDto(_firstTestPublisher.Name, _firstTestPublisher.Country);

        // Act
        var response = await Client.PostAsJsonAsync(_publisherRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseDto = await response.Content.ReadFromJsonAsync<PublisherDto>();
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().NotBeEmpty();
        responseDto.Name.Should().Be(_firstTestPublisher.Name);
        responseDto.Country.Should().Be(_firstTestPublisher.Country);
        responseDto.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(10));
        responseDto.UpdatedAt.Should().BeNull();

        var dbPublisher = await Context.Publishers.FirstOrDefaultAsync(x => x.Id == new PublisherId(responseDto.Id));
        dbPublisher.Should().NotBeNull();
        dbPublisher!.Name.Should().Be(_firstTestPublisher.Name);
        dbPublisher.Country.Should().Be(_firstTestPublisher.Country);
        dbPublisher.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(10));
        dbPublisher.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public async Task ShouldCreatePublisherWithEmptyCountryAsNull()
    {
        // Arrange
        var request = new CreatePublisherDto(_firstTestPublisher.Name, "   ");

        // Act
        var response = await Client.PostAsJsonAsync(_publisherRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseDto = await response.Content.ReadFromJsonAsync<PublisherDto>();
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().NotBeEmpty();
        responseDto.Name.Should().Be(_firstTestPublisher.Name);
        responseDto.Country.Should().BeNull();
        responseDto.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(10));
        responseDto.UpdatedAt.Should().BeNull();

        var dbPublisher = await Context.Publishers.SingleAsync(x => x.Id == new PublisherId(responseDto.Id));
        dbPublisher.Should().NotBeNull();
        dbPublisher!.Name.Should().Be(_firstTestPublisher.Name);
        dbPublisher.Country.Should().BeNull();
        dbPublisher.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(10));
        dbPublisher.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotCreatePublisherBecauseNameAlreadyTaken()
    {
        // Arrange
        var request = new CreatePublisherDto(_secondTestPublisher.Name, _secondTestPublisher.Country);

        // Act
        var response = await Client.PostAsJsonAsync(_publisherRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbPublisher = await Context.Publishers.SingleAsync();
        dbPublisher.Id.Should().Be(_secondTestPublisher.Id);
        dbPublisher.Name.Should().Be(_secondTestPublisher.Name);
    }

    [Fact]
    public async Task ShouldNotCreatePublisherBecauseNameAlreadyTakenIgnoringCase()
    {
        // Arrange
        var request = new CreatePublisherDto(_secondTestPublisher.Name.ToUpper(), null);

        // Act
        var response = await Client.PostAsJsonAsync(_publisherRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbPublisher = await Context.Publishers.SingleAsync();
        dbPublisher.Id.Should().Be(_secondTestPublisher.Id);
        dbPublisher.Name.Should().Be(_secondTestPublisher.Name);
    }

    [Fact]
    public async Task ShouldNotCreatePublisherBecauseNameIsInvalid()
    {
        // Arrange
        var request = new CreatePublisherDto("", null);

        // Act
        var response = await Client.PostAsJsonAsync(_publisherRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dbPublisher = await Context.Publishers.SingleAsync();
        dbPublisher.Id.Should().Be(_secondTestPublisher.Id);
    }

    [Fact]
    public async Task ShouldNotCreatePublisherBecauseCountryIsTooLong()
    {
        // Arrange
        var request = new CreatePublisherDto(_firstTestPublisher.Name, new string('a', 101));

        // Act
        var response = await Client.PostAsJsonAsync(_publisherRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dbPublisher = await Context.Publishers.SingleAsync();
        dbPublisher.Id.Should().Be(_secondTestPublisher.Id);
    }

    [Fact]
    public async Task ShouldUpdatePublisher()
    {
        // Arrange
        var request = new UpdatePublisherDto(
            _secondTestPublisher.Id.Value, _thirdTestPublisher.Name, _thirdTestPublisher.Country);

        // Act
        var response = await Client.PutAsJsonAsync(_publisherRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseDto = await response.Content.ReadFromJsonAsync<PublisherDto>();
        responseDto.Should().NotBeNull();
        responseDto!.Id.Should().Be(_secondTestPublisher.Id.Value);
        responseDto.Name.Should().Be(_thirdTestPublisher.Name);
        responseDto.Country.Should().Be(_thirdTestPublisher.Country);

        var dbPublisher = await Context.Publishers.SingleAsync(x => x.Id == _secondTestPublisher.Id);
        dbPublisher.Name.Should().Be(_thirdTestPublisher.Name);
        dbPublisher.Country.Should().Be(_thirdTestPublisher.Country);
        dbPublisher.CreatedAt.Should().BeCloseTo(_secondTestPublisher.CreatedAt, TimeSpan.FromMilliseconds(1));
        dbPublisher.UpdatedAt.Should().NotBeNull();
        dbPublisher.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(10));
        dbPublisher.UpdatedAt.Should().BeAfter(dbPublisher.CreatedAt);
    }

    [Fact]
    public async Task ShouldUpdatePublisherWithSameName()
    {
        // Arrange
        var request = new UpdatePublisherDto(
            _secondTestPublisher.Id.Value, _secondTestPublisher.Name, _thirdTestPublisher.Country);

        // Act
        var response = await Client.PutAsJsonAsync(_publisherRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var dbPublisher = await Context.Publishers.SingleAsync(x => x.Id == _secondTestPublisher.Id);
        dbPublisher.Name.Should().Be(_secondTestPublisher.Name);
        dbPublisher.Country.Should().Be(_thirdTestPublisher.Country);
        dbPublisher.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task ShouldNotUpdatePublisherBecauseNameAlreadyTaken()
    {
        // Arrange
        await AddFirstAndThirdPublishers();
        var request = new UpdatePublisherDto(
            _secondTestPublisher.Id.Value, _firstTestPublisher.Name, _secondTestPublisher.Country);

        // Act
        var response = await Client.PutAsJsonAsync(_publisherRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbPublisher = await Context.Publishers.SingleAsync(x => x.Id == _secondTestPublisher.Id);
        dbPublisher.Name.Should().Be(_secondTestPublisher.Name);
        dbPublisher.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotUpdatePublisherBecausePublisherNotFound()
    {
        // Arrange
        var request = new UpdatePublisherDto(
            PublisherId.New().Value, _thirdTestPublisher.Name, _thirdTestPublisher.Country);

        // Act
        var response = await Client.PutAsJsonAsync(_publisherRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var dbPublisher = await Context.Publishers.SingleAsync();
        dbPublisher.Id.Should().Be(_secondTestPublisher.Id);
        dbPublisher.Name.Should().Be(_secondTestPublisher.Name);
        dbPublisher.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotUpdatePublisherBecauseRequestIsInvalid()
    {
        // Arrange
        var request = new UpdatePublisherDto(_secondTestPublisher.Id.Value, "", null);

        // Act
        var response = await Client.PutAsJsonAsync(_publisherRoute, request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dbPublisher = await Context.Publishers.SingleAsync(x => x.Id == _secondTestPublisher.Id);
        dbPublisher.Name.Should().Be(_secondTestPublisher.Name);
        dbPublisher.Country.Should().Be(_secondTestPublisher.Country);
        dbPublisher.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public async Task ShouldDeletePublisher()
    {
        // Act
        var response = await Client.DeleteAsync($"{_publisherRoute}/{_secondTestPublisher.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var dbPublisher = await Context.Publishers.FirstOrDefaultAsync(x => x.Id == _secondTestPublisher.Id);
        dbPublisher.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotDeletePublisherBecausePublisherNotFound()
    {
        // Act
        var response = await Client.DeleteAsync($"{_publisherRoute}/{PublisherId.New()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var dbPublisher = await Context.Publishers.FirstOrDefaultAsync(x => x.Id == _secondTestPublisher.Id);
        dbPublisher.Should().NotBeNull();
    }

    [Fact]
    public async Task ShouldNotDeletePublisherBecauseItHasBooks()
    {
        // Arrange
        var genre = GenresTestData.FirstTestGenre();
        var author = AuthorsTestData.FirstTestAuthor();
        var book = BooksTestData.FirstTestBook(_secondTestPublisher.Id, [genre.Id], [author.Id]);

        await Context.Genres.AddAsync(genre);
        await Context.Authors.AddAsync(author);
        await Context.Books.AddAsync(book);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();

        // Act
        var response = await Client.DeleteAsync($"{_publisherRoute}/{_secondTestPublisher.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);

        var dbPublisher = await Context.Publishers.FirstOrDefaultAsync(x => x.Id == _secondTestPublisher.Id);
        dbPublisher.Should().NotBeNull();

        var dbBook = await Context.Books.SingleAsync(x => x.Id == book.Id);
        dbBook.PublisherId.Should().Be(_secondTestPublisher.Id);
    }

    [Fact]
    public async Task ShouldGetPublisherById()
    {
        // Act
        var response = await Client.GetAsync($"{_publisherRoute}/{_secondTestPublisher.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var publisherDto = await response.Content.ReadFromJsonAsync<PublisherDto>();
        publisherDto.Should().NotBeNull();
        publisherDto!.Id.Should().Be(_secondTestPublisher.Id.Value);
        publisherDto.Name.Should().Be(_secondTestPublisher.Name);
        publisherDto.Country.Should().Be(_secondTestPublisher.Country);
        publisherDto.CreatedAt.Should().BeCloseTo(_secondTestPublisher.CreatedAt, TimeSpan.FromMilliseconds(1));
        publisherDto.UpdatedAt.Should().BeNull();
    }

    [Fact]
    public async Task ShouldNotGetPublisherBecausePublisherNotFound()
    {
        // Act
        var response = await Client.GetAsync($"{_publisherRoute}/{PublisherId.New()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ShouldGetAllPublishers()
    {
        // Arrange
        await AddFirstAndThirdPublishers();

        // Act
        var response = await Client.GetAsync(_publisherRoute);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var publishers = await response.Content.ReadFromJsonAsync<List<PublisherDto>>();
        publishers.Should().NotBeNull();
        publishers!.Select(x => new { x.Id, x.Name, x.Country }).Should().BeEquivalentTo(new[]
        {
            new { Id = _firstTestPublisher.Id.Value,  _firstTestPublisher.Name,  _firstTestPublisher.Country },
            new { Id = _secondTestPublisher.Id.Value, _secondTestPublisher.Name, _secondTestPublisher.Country },
            new { Id = _thirdTestPublisher.Id.Value,  _thirdTestPublisher.Name,  _thirdTestPublisher.Country }
        });
    }

    private async Task AddFirstAndThirdPublishers()
    {
        await Context.Publishers.AddRangeAsync(_firstTestPublisher, _thirdTestPublisher);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task InitializeAsync()
    {
        await Context.Publishers.AddAsync(_secondTestPublisher);
        await Context.SaveChangesAsync();
        Context.ChangeTracker.Clear();
    }

    public async Task DisposeAsync()
    {
        await ClearDatabase();
    }
}