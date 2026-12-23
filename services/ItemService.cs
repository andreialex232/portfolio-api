using PortfolioApi.Models;

namespace PortfolioApi.Services;

interface IItemService
{
    List<PortfolioItem> GetAllItems();
    PortfolioItem? GetItemById(int id);
    PortfolioItem? ReplaceItemById(int id, CreateItemRequest request);
    PortfolioItem CreateItem(CreateItemRequest request);
    List<PortfolioItem> GetItemsByTechnology(string tech);
    bool DeleteItemById(int id);
}

class ItemService : IItemService
{
    List<PortfolioItem> items = new List<PortfolioItem>();
    int nextId = 1;

    public List<PortfolioItem> GetAllItems()
    {
        return items;
    }

    public PortfolioItem? GetItemById(int id)
    {
        return items.FirstOrDefault(p => p.Id == id);
    }

    public PortfolioItem? ReplaceItemById(int id, CreateItemRequest request)
    {
        PortfolioItem? found = items.FirstOrDefault(p => p.Id == id);
        if (found == null) return null;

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
        return newItem;
    }

    public PortfolioItem CreateItem(CreateItemRequest request)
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
        return newItem;
    }

    public List<PortfolioItem> GetItemsByTechnology(string tech)
    {
        List<PortfolioItem> result = items
                                        .Where(p => p.TechnologiesUsed
                                        .Any(x => string.Equals(x, tech.Trim(), StringComparison.OrdinalIgnoreCase)))
                                        .ToList();
        return result;
    }

    public bool DeleteItemById(int id)
    {
        PortfolioItem? found = items.FirstOrDefault(p => p.Id == id);
        if(found == null) return false;
        
        items.Remove(found);
        return true;
    }
}


