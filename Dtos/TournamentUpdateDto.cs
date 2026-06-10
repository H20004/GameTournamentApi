using System.ComponentModel.DataAnnotations;
using GameTournamentApi.Validation;

namespace GameTournamentApi.Dtos;

public class TournamentUpdateDto
{
    [Required]
    [MinLength(3)]
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int MaxPlayers { get; set; }

    [FutureDate(ErrorMessage = "Date cannot be in the past.")]
    public DateTime Date { get; set; }
}