using API.Models.Games;
using API.Modules.Errors;
using API.Settings;
using Application.Common.Interfaces.Queries;
using Application.Games.Commands;
using Application.Games.Dtos;
using Domain.Games;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace API.Controllers;

[ApiController]
[Route("games")]
public class GamesController(
    ISender sender,
    IGameQueries gameQueries,
    IOptions<ApplicationSettings> settings) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GameDto>>> GetAll(CancellationToken cancellationToken)
    {
        var entities = await gameQueries.GetAllAsync(cancellationToken);

        return entities.Select(GameDto.FromDomainModel).ToList();
    }

    [HttpGet("{id:guid}", Name = "GetGameById")]
    public async Task<ActionResult<GameDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var entity = await gameQueries.GetByIdAsync(new GameId(id), cancellationToken);

        return entity.Match<ActionResult<GameDto>>(
            g => GameDto.FromDomainModel(g),
            () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<GameDto>> Create(
        [FromBody] CreateGameRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateGameCommand
        {
            Title = request.Title,
            Description = request.Description,
            GenreIds = request.GenreIds,
            Attributes = request.Attributes?.ToDomainModel(),
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<GameDto>>(
            g =>
            {
                var dto = GameDto.FromDomainModel(g);
                return CreatedAtRoute("GetGameById", new { id = dto.Id }, dto);
            },
            e => e.ToObjectResult());
    }

    [HttpPut]
    public async Task<ActionResult<GameDto>> Update(
        [FromBody] UpdateGameRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateGameCommand
        {
            Id = request.Id,
            Title = request.Title,
            Description = request.Description,
            GenreIds = request.GenreIds,
            Attributes = request.Attributes?.ToDomainModel(),
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<GameDto>>(
            g => Ok(GameDto.FromDomainModel(g)),
            e => e.ToObjectResult());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteGameCommand
        {
            GameId = id,
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            _ => NoContent(),
            e => e.ToObjectResult());
    }

    [HttpPost("{id:guid}/images")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<GameImageDto>> UploadImage(
        Guid id,
        IFormFile? file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(new ValidationProblemDetails(
                new Dictionary<string, string[]>
                {
                    ["file"] = ["A non-empty file is required."],
                })
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "One or more validation errors occurred.",
            });
        }

        if (file.Length > settings.Value.MaxImageSizeBytes)
        {
            return BadRequest(new ValidationProblemDetails(
                new Dictionary<string, string[]>
                {
                    ["file"] = [$"File size must not exceed {settings.Value.MaxImageSizeBytes} bytes."],
                })
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "One or more validation errors occurred.",
            });
        }

        await using var stream = file.OpenReadStream();
        var command = new UploadGameImageCommand
        {
            GameId = id,
            OriginalName = file.FileName,
            FileStream = stream,
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<GameImageDto>>(
            image => StatusCode(StatusCodes.Status201Created, GameImageDto.FromDomainModel(image)),
            e => e.ToObjectResult());
    }
}
