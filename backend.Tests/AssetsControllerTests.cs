using backend.Controllers;
using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace backend.Tests.Controllers;

public class AssetsControllerTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    private static AssetsController CreateController(AppDbContext context)
    {
        return new AssetsController(
            context,
            NullLogger<AssetsController>.Instance);
    }
    [Fact]
    public async Task CreateAsset_AddsAssetToDatabase()
    {
        await using var context = CreateContext();
        var controller = CreateController(context);

        var asset = new Asset
        {
            Name = "Test Laptop",
            AssetTag = "LAP-001",
            Type = "Laptop"
        };

        var result = await controller.CreateAsset(asset);

        var savedAsset = await context.Assets.SingleAsync();

        Assert.Equal("Test Laptop", savedAsset.Name);
        Assert.Equal("LAP-001", savedAsset.AssetTag);
        Assert.Equal("Laptop", savedAsset.Type);

        Assert.IsType<CreatedAtActionResult>(result.Result);
    }

    [Fact]
    public async Task GetAssets_ReturnsAllAssets()
    {
        await using var context = CreateContext();

        context.Assets.AddRange(
            new Asset
            {
                Name = "Laptop",
                AssetTag = "LAP-001",
                Type = "Laptop"
            },
            new Asset
            {
                Name = "Printer",
                AssetTag = "PRN-001",
                Type = "Printer"
            });

        await context.SaveChangesAsync();

        var controller = CreateController(context);

        var result = await controller.GetAssets();

        var assets = Assert.IsAssignableFrom<IEnumerable<Asset>>(result.Value);

        Assert.Equal(2, assets.Count());
    }

    [Fact]
    public async Task GetAsset_WhenAssetExists_ReturnsAsset()
    {
        await using var context = CreateContext();

        var asset = new Asset
        {
            Name = "Desktop",
            AssetTag = "DESK-001",
            Type = "Desktop"
        };

        context.Assets.Add(asset);
        await context.SaveChangesAsync();

        var controller = CreateController(context);

        var result = await controller.GetAsset(asset.Id);

        Assert.NotNull(result.Value);
        Assert.Equal("DESK-001", result.Value.AssetTag);
    }

    [Fact]
    public async Task GetAsset_WhenAssetDoesNotExist_ReturnsNotFound()
    {
        await using var context = CreateContext();
        var controller = CreateController(context);

        var result = await controller.GetAsset(999);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task DeleteAsset_WhenAssetExists_RemovesAsset()
    {
        await using var context = CreateContext();

        var asset = new Asset
        {
            Name = "Old Printer",
            AssetTag = "PRN-OLD",
            Type = "Printer"
        };

        context.Assets.Add(asset);
        await context.SaveChangesAsync();

        var controller = CreateController(context);

        var result = await controller.DeleteAsset(asset.Id);

        Assert.IsType<NoContentResult>(result);

        Assert.Empty(context.Assets);
    }

    [Fact]
    public async Task DeleteAsset_WhenAssetDoesNotExist_ReturnsNotFound()
    {
        await using var context = CreateContext();
        var controller = CreateController(context);

        var result = await controller.DeleteAsset(999);

        Assert.IsType<NotFoundResult>(result);
    }
}
