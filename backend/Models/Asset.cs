namespace backend.Models;

public class Asset
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public required string AssetTag { get; set; }

    public required string Type { get; set; }

    public string? Brand { get; set; }

    public string? Model { get; set; }

    public string? SerialNumber { get; set; }

    public string? Location { get; set; }

    public string Status { get; set; } = "Active";

    public DateOnly? PurchaseDate { get; set; }
}