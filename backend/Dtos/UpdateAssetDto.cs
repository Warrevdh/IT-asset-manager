using System.ComponentModel.DataAnnotations;
using backend.Enums;

namespace backend.Dtos;

public class UpdateAssetDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string AssetTag { get; set; } = string.Empty;

    [Required]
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