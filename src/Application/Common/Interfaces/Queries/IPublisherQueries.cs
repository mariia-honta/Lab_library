using Domain.Publishers;
using LanguageExt;

namespace Application.Common.Interfaces.Queries;

public interface IPublisherQueries
{
    Task<IReadOnlyList<Publisher>> GetAll(CancellationToken cancellationToken);
    Task<Option<Publisher>> GetById(PublisherId id, CancellationToken cancellationToken);
}