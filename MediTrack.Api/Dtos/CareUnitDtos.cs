using System.ComponentModel.DataAnnotations;

namespace Meditrack.Api.Dtos;

public class CareUnitDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Location { get; set; }
}

public class CreateCareUnitRequest
{
    [Required]
    [MaxLength(160)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(160)]
    public string? Location { get; set; }
}