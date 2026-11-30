using Application.Common.Interfaces.Repositories;
using Application.Genres.Exceptions;
using Domain.Genres;
using LanguageExt;
using MediatR;

namespace Application.Genres.Commands;

public record CreateGenreCommand : IRequest<Either<GenreException, Genre>>
{
    public required string Name { get; init; }
}

public class CreateGenreCommandHandler(IGenreRepository genreRepository)
    : IRequestHandler<CreateGenreCommand, Either<GenreException, Genre>>
{
    public async Task<Either<GenreException, Genre>> Handle(
        CreateGenreCommand request,
        CancellationToken cancellationToken)
    {
        var existingGenre = await genreRepository.GetByNameAsync(request.Name, cancellationToken);

        return await existingGenre.MatchAsync(
            g => new GenreAlreadyExistsException(g.Id),
            () => CreateEntityAsync(request.Name, cancellationToken));
    }

    private async Task<Either<GenreException, Genre>> CreateEntityAsync(
        string name,
        CancellationToken cancellationToken)
    {
        try
        {
            var entity = Genre.New(GenreId.New(), name);

            return await genreRepository.AddAsync(entity, cancellationToken);
        }
        catch (Exception exception)
        {
            return new UnhandledGenreException(GenreId.Empty(), exception);
        }
    }
}
