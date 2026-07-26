namespace backend.Dtos;
using backend.Enums;

public class AssetDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string AssetTag { get; set; } = string.Empty;
    public AssetType Type { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public string? SerialNumber { get; set; }
    public string? Location { get; set; }
    public AssetStatus Status { get; set; } = AssetStatus.Active;
    public DateOnly? PurchaseDate { get; set; }
}