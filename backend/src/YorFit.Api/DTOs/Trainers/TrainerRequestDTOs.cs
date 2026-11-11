using System.ComponentModel.DataAnnotations;

namespace YorFit.Api.DTOs.Trainers;

public sealed record CreateTrainerDTO
{
    [Required]
    public Guid IdEmpleado { get; init; }

    [Required, MaxLength(100)]
    public required string Especialidad { get; init; }
}

public sealed record UpdateTrainerDTO
{
    [Required, MaxLength(100)]
    public required string Especialidad { get; init; }
}
