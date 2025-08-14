namespace SlowMauiApp.Services;

internal interface IItemService
{
    Task<List<Item>> GetItemsAsync();
}
