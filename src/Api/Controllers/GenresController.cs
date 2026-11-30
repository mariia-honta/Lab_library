using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Genres.Commands;
using Domain.Genres;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("genres")]
[ApiController]
public class GenresController(ISender sender, IGenreQueries genreQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GenreDto>>> GetGenres(CancellationToken cancellationToken)
    {
        var genres = await genreQueries.GetAll(cancellationToken);
        return genres.Select(GenreDto.FromDomainModel).ToList();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GenreDto>> GetGenre(Guid id, CancellationToken cancellationToken)
    {
        var genre = await genreQueries.GetById(new GenreId(id), cancellationToken);

        return genre.Match<ActionResult<GenreDto>>(
            g => GenreDto.FromDomainModel(g),
            () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<GenreDto>> CreateGenre(
        [FromBody] CreateGenreDto request,
        CancellationToken cancellationToken)
    {
        var command = new CreateGenreCommand
        {
            Name = request.Name
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<GenreDto>>(
            g => CreatedAtAction(nameof(GetGenre), new { id = g.Id.Value }, GenreDto.FromDomainModel(g)),
            e => e.ToObjectResult());
    }

    [HttpPut]
    public async Task<ActionResult<GenreDto>> UpdateGenre(
        [FromBody] UpdateGenreDto request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateGenreCommand
        {
            GenreId = request.Id,
            Name = request.Name
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<GenreDto>>(
            g => GenreDto.FromDomainModel(g),
            e => e.ToObjectResult());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteGenre(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new DeleteGenreCommand { GenreId = id }, cancellationToken);

        return result.Match<IActionResult>(
            _ => NoContent(),
            e => e.ToObjectResult());
    }
}