using Domain.Publishers;

namespace Api.Dtos;

public record PublisherDto(Guid Id, string Name, string? Country, DateTime CreatedAt, DateTime? UpdatedAt)
{
    public static PublisherDto FromDomainModel(Publisher publisher)
        => new(publisher.Id.Value, publisher.Name, publisher.Country, publisher.CreatedAt, publisher.UpdatedAt);
}

public record CreatePublisherDto(string Name, string? Country);

public record UpdatePublisherDto(Guid Id, string Name, string? Country);