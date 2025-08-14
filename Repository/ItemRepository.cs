namespace SlowMauiApp.Repository;

public class ItemRepository : IItemRepository
{
    public Task<List<Item>> GetItemsAsync()
    {
        var items = new List<Item>();
        for (int i = 0; i < 50; i++)
        {
            items.Add(new Item { Value = $"Item {i}" });
        }
        return Task.FromResult(items);
    }
}
