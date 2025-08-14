namespace SlowMauiApp.Repository;

internal interface IItemRepository
{
    Task<List<Item>> GetItemsAsync();
}
