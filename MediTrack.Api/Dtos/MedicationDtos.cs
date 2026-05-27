using System.ComponentModel.DataAnnotations;

namespace Meditrack.Api.Dtos;

public class MedicationDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string AtcCode { get; set; } = string.Empty;
    public string Form { get; set; } = string.Empty;
    public string Strength { get; set; } = string.Empty;
    public int CurrentStock { get; set; }
    public int MinimumStock { get; set; }
    public bool IsBelowMinimumStock { get; set; }
}

public class CreateMedicationRequest
{
    [Required]
    [MaxLength(160)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string AtcCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(80)]
    public string Form { get; set; } = string.Empty;

    [Required]
    [MaxLength(80)]
    public string Strength { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int CurrentStock { get; set; }

    [Range(0, int.MaxValue)]
    public int MinimumStock { get; set; }
}

public class UpdateMedicationRequest
{
    [Required]
    [MaxLength(160)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string AtcCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(80)]
    public string Form { get; set; } = string.Empty;

    [Required]
    [MaxLength(80)]
    public string Strength { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int CurrentStock { get; set; }

    [Range(0, int.MaxValue)]
    public int MinimumStock { get; set; }
}