using Api.Dtos;
using Api.Modules.Errors;
using Application.Authors.Commands;
using Application.Common.Interfaces.Queries;
using Domain.Authors;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("authors")]
[ApiController]
public class AuthorsController(ISender sender, IAuthorQueries authorQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AuthorDto>>> GetAuthors(CancellationToken cancellationToken)
    {
        var authors = await authorQueries.GetAll(cancellationToken);
        return authors.Select(AuthorDto.FromDomainModel).ToList();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AuthorDto>> GetAuthor(Guid id, CancellationToken cancellationToken)
    {
        var author = await authorQueries.GetById(new AuthorId(id), cancellationToken);

        return author.Match<ActionResult<AuthorDto>>(
            a => AuthorDto.FromDomainModel(a),
            () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<AuthorDto>> CreateAuthor(
        [FromBody] CreateAuthorDto request,
        CancellationToken cancellationToken)
    {
        var command = new CreateAuthorCommand
        {
            FullName = request.FullName,
            Country = request.Country,
            BirthYear = request.BirthYear
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<AuthorDto>>(
            a => CreatedAtAction(nameof(GetAuthor), new { id = a.Id.Value }, AuthorDto.FromDomainModel(a)),
            e => e.ToObjectResult());
    }

    [HttpPut]
    public async Task<ActionResult<AuthorDto>> UpdateAuthor(
        [FromBody] UpdateAuthorDto request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateAuthorCommand
        {
            AuthorId = request.Id,
            FullName = request.FullName,
            Country = request.Country,
            BirthYear = request.BirthYear
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<AuthorDto>>(
            a => AuthorDto.FromDomainModel(a),
            e => e.ToObjectResult());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAuthor(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteAuthorCommand { AuthorId = id }, cancellationToken);

        return result.Match<IActionResult>(
            _ => NoContent(),
            e => e.ToObjectResult());
    }
}