namespace SlowMauiApp.Services;

/// <summary>
/// Service responsible for retrieving <see cref="Item"/> data from a remote source.
/// </summary>
public class ItemService : IItemService
{
    private readonly HttpClient _httpClient;

    /// <summary>
    /// Initializes a new instance of the <see cref="ItemService"/> class.
    /// </summary>
    /// <param name="httpClient">The HTTP client used for making requests.</param>
    public ItemService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Asynchronously retrieves a list of <see cref="Item"/> objects from a remote URL.
    /// </summary>
    /// <returns>A list of <see cref="Item"/> objects, or an empty list if the request fails.</returns>
    public async Task<List<Item>> GetItemsAsync()
    {
        var url = "https://gist.githubusercontent.com/alex-capo/6232817b70e2af11cadf4308b3576335/raw";

        try
        {
            // Fetch and deserialize the JSON data into a list of Item objects.
            var items = await _httpClient.GetFromJsonAsync<List<Item>>(url);
            return items ?? [];
        }
        catch (Exception)
        {
            // Return an empty list if any error occurs.
            return [];
        }
    }
}