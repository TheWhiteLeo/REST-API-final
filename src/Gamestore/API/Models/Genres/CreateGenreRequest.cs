using System.ComponentModel.DataAnnotations;

namespace API.Models.Genres;

public record CreateGenreRequest(
    [Required] string Name);
