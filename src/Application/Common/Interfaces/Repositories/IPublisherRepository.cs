using Domain.Publishers;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IPublisherRepository
{
    Task<Option<Publisher>> GetById(PublisherId id, CancellationToken cancellationToken);
    Task<Option<Publisher>> GetByName(string name, CancellationToken cancellationToken);
    Task<bool> HasBooks(PublisherId id, CancellationToken cancellationToken);
    Task<Publisher> Add(Publisher publisher, CancellationToken cancellationToken);
    Task<Publisher> Update(Publisher publisher, CancellationToken cancellationToken);
    Task Delete(Publisher publisher, CancellationToken cancellationToken);
}