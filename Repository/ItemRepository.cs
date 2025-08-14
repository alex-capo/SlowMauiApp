namespace SlowMauiApp.Repository;

/// <summary>
/// Repository that provides a list of <see cref="Item"/> objects.
/// </summary>
public class ItemRepository : IItemRepository
{
    /// <summary>
    /// Asynchronously retrieves a list of <see cref="Item"/> objects.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains the list of items.</returns>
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