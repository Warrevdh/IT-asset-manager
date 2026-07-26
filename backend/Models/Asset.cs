using backend.Enums;

namespace backend.Models;

public class Asset
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public required string AssetTag { get; set; }

    public AssetType Type { get; set; }

    public string? Brand { get; set; }

    public string? Model { get; set; }

    public string? SerialNumber { get; set; }

    public string? Location { get; set; }

    public AssetStatus Status { get; set; } = AssetStatus.Active;

    public DateOnly? PurchaseDate { get; set; }
}