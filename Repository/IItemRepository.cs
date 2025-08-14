namespace SlowMauiApp.Repository;

/// <summary>
/// Interface for a repository that provides access to <see cref="Item"/> data.
/// </summary>
internal interface IItemRepository
{
    /// <summary>
    /// Asynchronously retrieves a list of <see cref="Item"/> objects.
    /// </summary>
    /// <returns>A list of <see cref="Item"/> objects.</returns>
    Task<List<Item>> GetItemsAsync();
}