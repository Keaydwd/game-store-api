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
public class GenresController(
    ISender sender,
    IGenreQueries genreQueries) : ControllerBase
{
    [HttpGet("{genreId:guid}")]
    public async Task<ActionResult<GenreDto>> GetGenre(
        [FromRoute] Guid genreId,
        CancellationToken cancellationToken)
    {
        if (genreId == Guid.Empty)
        {
            ModelState.AddModelError(nameof(genreId), "Genre id must not be empty.");
            return ValidationProblem(ModelState);
        }

        var genre = await genreQueries.GetById(new GenreId(genreId), cancellationToken);

        return genre.Match<ActionResult<GenreDto>>(
            g => GenreDto.FromDomainModel(g),
            () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<GenreDto>> CreateGenre(
        [FromBody] CreateGenreDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateGenreCommand
        {
            Name = request.Name
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<GenreDto>>(
            g => GenreDto.FromDomainModel(g),
            e => e.ToObjectResult());
    }
}