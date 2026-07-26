using backend.Data;
using backend.Models;
using backend.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AssetsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<AssetsController> _logger;

    public AssetsController(AppDbContext context, ILogger<AssetsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Asset>>> GetAssets()
    {
        return await _context.Assets.ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Asset>> GetAsset(int id)
    {
        var asset = await _context.Assets.FindAsync(id);

        if (asset is null)
        {
            _logger.LogWarning("Asset with ID {AssetId} not found.", id);
            return NotFound();
        }

        return asset;
    }

    [HttpPost]
    public async Task<ActionResult<AssetDto>> CreateAsset(CreateAssetDto assetDto)
    {
        var assetTagExists = await _context.Assets
            .AnyAsync(a => a.AssetTag == assetDto.AssetTag);

        if (assetTagExists)
        {
            _logger.LogWarning(
                "Attempted to create asset with duplicate tag {AssetTag}",
                assetDto.AssetTag);

            return Conflict(new
            {
                message = $"An asset with tag '{assetDto.AssetTag}' already exists."
            });
        }
        
        var asset = new Asset
        {
            Name = assetDto.Name,
            AssetTag = assetDto.AssetTag,
            Type = assetDto.Type,
            Brand = assetDto.Brand,
            Model = assetDto.Model,
            SerialNumber = assetDto.SerialNumber,
            Location = assetDto.Location,
            Status = assetDto.Status,
            PurchaseDate = assetDto.PurchaseDate
        };

        _context.Assets.Add(asset);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created new asset with ID {AssetId}.", asset.Id);

        var result = ToDto(asset);

        return CreatedAtAction(
            nameof(GetAsset),
            new { id = asset.Id },
            result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsset(int id, UpdateAssetDto assetDto)
    {
        var asset = await _context.Assets.FindAsync(id);

        if (asset is null)
        {
            _logger.LogWarning("Asset with ID {AssetId} not found.", id);
            return NotFound();
        }

        var assetTagExists = await _context.Assets
            .AnyAsync(a => a.AssetTag == assetDto.AssetTag && a.Id != id);

        if (assetTagExists)
        {
            _logger.LogWarning(
                "Attempted to update asset {AssetId} with duplicate tag {AssetTag}",
                id,
                assetDto.AssetTag);

            return Conflict(new
            {
                message = $"An asset with tag '{assetDto.AssetTag}' already exists."
            });
        }

        // Update the asset properties
        asset.Name = assetDto.Name;
        asset.AssetTag = assetDto.AssetTag;
        asset.Type = assetDto.Type;
        asset.Brand = assetDto.Brand;
        asset.Model = assetDto.Model;
        asset.SerialNumber = assetDto.SerialNumber;
        asset.Location = assetDto.Location;
        asset.Status = assetDto.Status;
        asset.PurchaseDate = assetDto.PurchaseDate;

        try
        {
            await _context.SaveChangesAsync();
            _logger.LogInformation("Asset with ID {AssetId} updated.", asset.Id);
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Assets.AnyAsync(a => a.Id == id))
            {
                _logger.LogWarning("Asset with ID {AssetId} not found.", id);
                return NotFound();
            }

            _logger.LogError("Concurrency error occurred while updating asset with ID {AssetId}.", id);
            throw;
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsset(int id)
    {
        var asset = await _context.Assets.FindAsync(id);

        if (asset is null)
        {
            _logger.LogWarning("Asset with ID {AssetId} not found.", id);   
            return NotFound();
        }

        _context.Assets.Remove(asset);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Asset with ID {AssetId} deleted.", id);

        return NoContent();
    }

    private static AssetDto ToDto(Asset asset)
    {
        return new AssetDto
        {
            Id = asset.Id,
            Name = asset.Name,
            AssetTag = asset.AssetTag,
            Type = asset.Type,
            Brand = asset.Brand,
            Model = asset.Model,
            SerialNumber = asset.SerialNumber,
            Location = asset.Location,
            Status = asset.Status,
            PurchaseDate = asset.PurchaseDate
        };
    }
}