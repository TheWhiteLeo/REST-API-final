using API.Models.Genres;
using API.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Genres.Commands;
using Application.Genres.Dtos;
using Domain.Genres;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("genres")]
public class GenresController(ISender sender, IGenreQueries genreQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GenreDto>>> GetAll(CancellationToken cancellationToken)
    {
        var entities = await genreQueries.GetAllAsync(cancellationToken);

        return entities.Select(GenreDto.FromDomainModel).ToList();
    }

    [HttpGet("{id:guid}", Name = "GetGenreById")]
    public async Task<ActionResult<GenreDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var entity = await genreQueries.GetByIdAsync(new GenreId(id), cancellationToken);

        return entity.Match<ActionResult<GenreDto>>(
            g => GenreDto.FromDomainModel(g),
            () => NotFound());
    }

    [HttpPost]
    public async Task<ActionResult<GenreDto>> Create(
        [FromBody] CreateGenreRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateGenreCommand
        {
            Name = request.Name,
        };

        var result = await sender.Send(command, cancellationToken);

        return result.Match<ActionResult<GenreDto>>(
            g =>
            {
                var dto = GenreDto.FromDomainModel(g);
                return CreatedAtRoute("GetGenreById", new { id = dto.Id }, dto);
            },
            e => e.ToObjectResult());
    }
}
