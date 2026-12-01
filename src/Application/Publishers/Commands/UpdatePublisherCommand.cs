using Application.Common.Interfaces.Repositories;
using Application.Publishers.Exceptions;
using Domain.Publishers;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Publishers.Commands;

public record UpdatePublisherCommand : IRequest<Either<PublisherException, Publisher>>
{
    public required Guid PublisherId { get; init; }
    public required string Name { get; init; }
    public string? Country { get; init; }
}

public class UpdatePublisherCommandHandler(IPublisherRepository publisherRepository)
    : IRequestHandler<UpdatePublisherCommand, Either<PublisherException, Publisher>>
{
    public async Task<Either<PublisherException, Publisher>> Handle(
        UpdatePublisherCommand request,
        CancellationToken cancellationToken)
    {
        var publisherId = new PublisherId(request.PublisherId);
        var publisher = await publisherRepository.GetById(publisherId, cancellationToken);

        return await publisher.MatchAsync(
            p => CheckDuplicates(p.Id, request.Name, cancellationToken)
                .BindAsync(_ => UpdateEntity(p, request, cancellationToken)),
            () => new PublisherNotFoundException(publisherId));
    }

    private async Task<Either<PublisherException, Unit>> CheckDuplicates(
        PublisherId currentPublisherId,
        string name,
        CancellationToken cancellationToken)
    {
        var publisher = await publisherRepository.GetByName(name, cancellationToken);

        return publisher.Match<Either<PublisherException, Unit>>(
            p => p.Id == currentPublisherId ? Unit.Default : new PublisherAlreadyExistsException(p.Id),
            () => Unit.Default);
    }

    private async Task<Either<PublisherException, Publisher>> UpdateEntity(
        Publisher publisher,
        UpdatePublisherCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            publisher.UpdateDetails(request.Name, request.Country);
            return await publisherRepository.Update(publisher, cancellationToken);
        }
        catch (Exception exception)
        {
            return new PublisherUnhandledException(publisher.Id, exception);
        }
    }
}