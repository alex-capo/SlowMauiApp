namespace SlowMauiApp.Services;

/// <summary>
/// Defines a contract for retrieving <see cref="Item"/> objects from a service.
/// </summary>
internal interface IItemService
{
    /// <summary>
    /// Asynchronously retrieves a list of <see cref="Item"/> objects.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains the list of items.</returns>
    Task<List<Item>> GetItemsAsync();
}