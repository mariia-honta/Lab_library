using Application.Common.Interfaces.Repositories;
using Application.Publishers.Exceptions;
using Domain.Publishers;
using LanguageExt;
using MediatR;
using Unit = LanguageExt.Unit;

namespace Application.Publishers.Commands;

public record DeletePublisherCommand : IRequest<Either<PublisherException, Unit>>
{
    public required Guid PublisherId { get; init; }
}

public class DeletePublisherCommandHandler(IPublisherRepository publisherRepository)
    : IRequestHandler<DeletePublisherCommand, Either<PublisherException, Unit>>
{
    public async Task<Either<PublisherException, Unit>> Handle(
        DeletePublisherCommand request,
        CancellationToken cancellationToken)
    {
        var publisherId = new PublisherId(request.PublisherId);
        var publisher = await publisherRepository.GetById(publisherId, cancellationToken);

        return await publisher.MatchAsync(
            p => CheckHasNoBooks(p.Id, cancellationToken)
                .BindAsync(_ => DeleteEntity(p, cancellationToken)),
            () => new PublisherNotFoundException(publisherId));
    }

    private async Task<Either<PublisherException, Unit>> CheckHasNoBooks(
        PublisherId publisherId,
        CancellationToken cancellationToken)
    {
        var hasBooks = await publisherRepository.HasBooks(publisherId, cancellationToken);

        if (hasBooks)
        {
            return new PublisherHasBooksException(publisherId);
        }

        return Unit.Default;
    }

    private async Task<Either<PublisherException, Unit>> DeleteEntity(
        Publisher publisher,
        CancellationToken cancellationToken)
    {
        try
        {
            await publisherRepository.Delete(publisher, cancellationToken);
            return Unit.Default;
        }
        catch (Exception exception)
        {
            return new PublisherUnhandledException(publisher.Id, exception);
        }
    }
}