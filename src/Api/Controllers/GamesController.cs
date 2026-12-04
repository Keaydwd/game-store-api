using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Games.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[Route("games")]
[ApiController]
public class GamesController(
    ISender sender,
    IGameQueries gameQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GameDto>>> GetGames(CancellationToken cancellationToken)
    {
        var games = await gameQueries.GetAll(cancellationToken);

        return games.Select(GameDto.FromDomainModel).ToList();
    }

    [HttpPost]
    public async Task<ActionResult<GameDto>> CreateGame(
        [FromBody] CreateGameDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateGameCommand
        {
            Title = request.Title,
            Description = request.Description,
            GenreIds = request.GenreIds,
            Details = request.Details?.ToDomainModel()
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<GameDto>>(
            g => GameDto.FromDomainModel(g),
            e => e.ToObjectResult());
    }
    
    [HttpPut]
    public async Task<ActionResult<GameDto>> UpdateGame(
        [FromBody] UpdateGameDto request,
        CancellationToken cancellationToken)
    {
        var input = new UpdateGameCommand
        {
            GameId = request.Id,
            Title = request.Title,
            Description = request.Description,
            GenreIds = request.GenreIds,
            Details = request.Details?.ToDomainModel()
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<GameDto>>(
            g => GameDto.FromDomainModel(g),
            e => e.ToObjectResult());
    }

    [HttpDelete("{gameId:guid}")]
    public async Task<ActionResult> DeleteGame(
        [FromRoute] Guid gameId,
        CancellationToken cancellationToken)
    {
        var input = new DeleteGameCommand
        {
            GameId = gameId
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult>(
            _ => NoContent(),
            e => e.ToObjectResult());
    }
    
    [HttpPost("{gameId:guid}/images")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<GameImageDto>> UploadImage(
        [FromRoute] Guid gameId,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();

        var input = new UploadGameImageCommand
        {
            GameId = gameId,
            OriginalName = file.FileName,
            FileStream = stream
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<GameImageDto>>(
            i => GameImageDto.FromDomainModel(i),
            e => e.ToObjectResult());
    }
}