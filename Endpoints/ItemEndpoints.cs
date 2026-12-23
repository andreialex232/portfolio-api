using PortfolioApi.Models;

using PortfolioApi.Services;

namespace PortfolioApi.Endpoints;

static class ItemEndpoints
{
    public static void MapItemEndpoints(this WebApplication app)
    {

        // Get 
        app.MapGet("/items", (IItemService service, string? tech) =>
        {
            if (string.IsNullOrWhiteSpace(tech)) return Results.Ok(service.GetAllItems());
            List<PortfolioItem> found = service.GetItemsByTechnology(tech);
            return Results.Ok(found);
        });

        // Get one by id
        app.MapGet("/items/{id:int}", (int id, IItemService service) =>
        {
            PortfolioItem? found = service.GetItemById(id);
            if (found == null) return Results.NotFound();
            return Results.Ok(found);
        });

        // Post
        app.MapPost("/items", (IItemService service, CreateItemRequest request) =>
        {
            PortfolioItem newItem = service.CreateItem(request);
            return Results.Created("/items/" + newItem.Id, newItem);
        });

        // Put
        app.MapPut("/items/{id:int}", (int id, IItemService service, CreateItemRequest request) =>
        {
            PortfolioItem? updated = service.ReplaceItemById(id, request);
            if (updated == null) return Results.NotFound();
            return Results.Ok(updated);
        });

        // Delete
        app.MapDelete("/items/{id:int}", (int id, IItemService service) =>
        {
            if (service.DeleteItemById(id))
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