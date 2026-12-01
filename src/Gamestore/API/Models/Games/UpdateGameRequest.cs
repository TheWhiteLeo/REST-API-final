using System.ComponentModel.DataAnnotations;

namespace API.Models.Games;

public record UpdateGameRequest(
    [Required] Guid Id,
    [Required] string Title,
    [Required] string Description,
    [Required, MinLength(1)] IReadOnlyList<Guid> GenreIds,
    GameAttributesModel? Attributes = null);
