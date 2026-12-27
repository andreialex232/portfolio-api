using PortfolioApi.Models;

using PortfolioApi.Services;

namespace PortfolioApi.Endpoints;

static class ItemEndpoints
{
    public static void MapItemEndpoints(this WebApplication app)
    {

        // Get 
        app.MapGet("/items", async (IItemService service, string? tech, CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(tech)) return Results.Ok(await service.GetAllItemsAsync(ct));
            List<PortfolioItem> found = await service.GetItemsByTechnologyAsync(tech, ct);
            return Results.Ok(found);
        });

        // Get one by id
        app.MapGet("/items/{id:int}", async (int id, IItemService service, CancellationToken ct) =>
        {
            PortfolioItem? found = await service.GetItemByIdAsync(id, ct);
            if (found == null) return Results.NotFound();
            return Results.Ok(found);
        });

        // Post
        app.MapPost("/items", async (IItemService service, CreateItemRequest request, CancellationToken ct) =>
        {
            PortfolioItem newItem = await service.CreateItemAsync(request, ct);
            return Results.Created("/items/" + newItem.Id, newItem);
        })
        .Produces<PortfolioItem>(201);

        // Put
        app.MapPut("/items/{id:int}", async (int id, IItemService service, CreateItemRequest request, CancellationToken ct) =>
        {
            PortfolioItem? updated = await service.ReplaceItemByIdAsync(id, request, ct);
            if (updated == null) return Results.NotFound();
            return Results.Ok(updated);
        });

        // Delete
        app.MapDelete("/items/{id:int}", async (int id, IItemService service, CancellationToken ct) =>
        {
            if (await service.DeleteItemByIdAsync(id, ct))
            {
                return Results.NoContent();
            }
            else
            {
                return Results.NotFound();
            }
        });
    }
}