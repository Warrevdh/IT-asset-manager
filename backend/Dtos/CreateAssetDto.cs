using backend.Enums;
using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public class CreateAssetDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string AssetTag { get; set; } = string.Empty;

    public AssetType Type { get; set; }

    [MaxLength(100)]
    public string? Brand { get; set; }

    [MaxLength(100)]
    public string? Model { get; set; }

    [MaxLength(100)]
    public string? SerialNumber { get; set; }

    [MaxLength(100)]
    public string? Location { get; set; }

    public AssetStatus Status { get; set; } = AssetStatus.Active;

    public DateOnly? PurchaseDate { get; set; }
}