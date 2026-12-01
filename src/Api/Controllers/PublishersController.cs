using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Publishers.Commands;
using Domain.Publishers;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("publishers")]
[ApiController]
public class PublishersController(ISender sender, IPublisherQueries publisherQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PublisherDto>>> GetPublishers(CancellationToken cancellationToken)
    {
        var publishers = await publisherQueries.GetAll(cancellationToken);
        return publishers.Select(PublisherDto.FromDomainModel).ToList();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PublisherDto>> GetPublisher(Guid id, CancellationToken cancellationToken)
    {
        var publisher = await publisherQueries.GetById(new PublisherId(id), cancellationToken);

        return publisher.Match<ActionResult<PublisherDto>>(
            p => PublisherDto.FromDomainModel(p),
            () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<PublisherDto>> CreatePublisher(
        [FromBody] CreatePublisherDto request,
        CancellationToken cancellationToken)
    {
        var command = new CreatePublisherCommand
        {
            Name = request.Name,
            Country = request.Country
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<PublisherDto>>(
            p => CreatedAtAction(nameof(GetPublisher), new { id = p.Id.Value }, PublisherDto.FromDomainModel(p)),
            e => e.ToObjectResult());
    }

    [HttpPut]
    public async Task<ActionResult<PublisherDto>> UpdatePublisher(
        [FromBody] UpdatePublisherDto request,
        CancellationToken cancellationToken)
    {
        var command = new UpdatePublisherCommand
        {
            PublisherId = request.Id,
            Name = request.Name,
            Country = request.Country
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<PublisherDto>>(
            p => PublisherDto.FromDomainModel(p),
            e => e.ToObjectResult());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeletePublisher(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeletePublisherCommand { PublisherId = id }, cancellationToken);

        return result.Match<IActionResult>(
            _ => NoContent(),
            e => e.ToObjectResult());
    }
}