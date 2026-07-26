using backend.Data;
using backend.Models;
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
    public async Task<ActionResult<Asset>> CreateAsset(Asset asset)
    {
        _context.Assets.Add(asset);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created new asset with ID {AssetId}.", asset.Id);

        return CreatedAtAction(
            nameof(GetAsset),
            new { id = asset.Id },
            asset);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsset(int id, Asset asset)
    {
        if (id != asset.Id)
        {
            _logger.LogWarning("Asset ID in the URL ({UrlId}) does not match the asset ID in the body ({BodyId}).", id, asset.Id);
            return BadRequest();
        }

        _context.Entry(asset).State = EntityState.Modified;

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
}