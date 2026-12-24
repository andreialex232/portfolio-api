using PortfolioApi.Models;

namespace PortfolioApi.Services;

interface IItemService
{
    Task<List<PortfolioItem>> GetAllItemsAsync(CancellationToken ct);
    Task<PortfolioItem?> GetItemByIdAsync(int id, CancellationToken ct);
    Task<PortfolioItem?> ReplaceItemByIdAsync(int id, CreateItemRequest request, CancellationToken ct);
    Task<PortfolioItem> CreateItemAsync(CreateItemRequest request, CancellationToken ct);
    Task<List<PortfolioItem>> GetItemsByTechnologyAsync(string tech, CancellationToken ct);
    Task<bool> DeleteItemByIdAsync(int id, CancellationToken ct);
}

class ItemService : IItemService
{
    List<PortfolioItem> items = new List<PortfolioItem>();
    int nextId = 1;

    // items
    public Task<List<PortfolioItem>> GetAllItemsAsync(CancellationToken ct)
    {
        return Task.FromResult(items);
    }

    // item
    public Task<PortfolioItem?> GetItemByIdAsync(int id, CancellationToken ct)
    {
        PortfolioItem? item = items.FirstOrDefault(p => p.Id == id);
        return Task.FromResult(item);
    }

    // null or newItem
    public Task<PortfolioItem?> ReplaceItemByIdAsync(int id, CreateItemRequest request, CancellationToken ct)
    {
        PortfolioItem? found = items.FirstOrDefault(p => p.Id == id);
        if(found == null) return Task.FromResult<PortfolioItem?>(null);

        PortfolioItem newItem = new PortfolioItem(
            id,
            request.Title,
            request.Description,
            request.ShortDescription,
            request.TechnologiesUsed,
            request.LiveUrl,
            request.GithubUrl,
            request.PreviewUrl
        );

        int position = items.IndexOf(found);
        items[position] = newItem;
        
        return Task.FromResult<PortfolioItem?>(newItem);
    }

    // newItem
    public Task<PortfolioItem> CreateItemAsync(CreateItemRequest request, CancellationToken ct)
    {
        PortfolioItem newItem = new PortfolioItem(
            nextId,
            request.Title,
            request.Description,
            request.ShortDescription,
            request.TechnologiesUsed,
            request.LiveUrl,
            request.GithubUrl,
            request.PreviewUrl
        );
        items.Add(newItem);
        nextId++;
        return Task.FromResult(newItem);
    }

    // result or []
    public Task<List<PortfolioItem>> GetItemsByTechnologyAsync(string tech, CancellationToken ct)
    {
        List<PortfolioItem> result = items
                                        .Where(p => p.TechnologiesUsed
                                        .Any(x => string.Equals(x, tech.Trim(), StringComparison.OrdinalIgnoreCase)))
                                        .ToList();
        return Task.FromResult(result);
    }

    // true or false
    public Task<bool> DeleteItemByIdAsync(int id, CancellationToken ct)
    {
        PortfolioItem? found = items.FirstOrDefault(p => p.Id == id);
        if(found == null) return Task.FromResult(false);
        
        items.Remove(found);
        return Task.FromResult(true);
    }
}


