using Application.Common.Interfaces.Repositories;
using Application.Publishers.Exceptions;
using Domain.Publishers;
using LanguageExt;
using MediatR;

namespace Application.Publishers.Commands;

public record CreatePublisherCommand : IRequest<Either<PublisherException, Publisher>>
{
    public required string Name { get; init; }
    public string? Country { get; init; }
}

public class CreatePublisherCommandHandler(IPublisherRepository publisherRepository)
    : IRequestHandler<CreatePublisherCommand, Either<PublisherException, Publisher>>
{
    public async Task<Either<PublisherException, Publisher>> Handle(
        CreatePublisherCommand request,
        CancellationToken cancellationToken)
    {
        var existingPublisher = await publisherRepository.GetByName(request.Name, cancellationToken);

        return await existingPublisher.MatchAsync(
            p => new PublisherAlreadyExistsException(p.Id),
            () => CreateEntity(request, cancellationToken));
    }

    private async Task<Either<PublisherException, Publisher>> CreateEntity(
        CreatePublisherCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            var publisher = Publisher.New(PublisherId.New(), request.Name, request.Country);
            return await publisherRepository.Add(publisher, cancellationToken);
        }
        catch (Exception exception)
        {
            return new PublisherUnhandledException(PublisherId.Empty(), exception);
        }
    }
}