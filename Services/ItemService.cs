namespace SlowMauiApp.Services;

public class ItemService : IItemService
{
    private readonly HttpClient _httpClient;

    public ItemService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Item>> GetItemsAsync()
    {
        var url = "https://gist.githubusercontent.com/alex-capo/6232817b70e2af11cadf4308b3576335/raw";

        try
        {
            var items = await _httpClient.GetFromJsonAsync<List<Item>>(url);
            return items ?? new List<Item>();
        }
        catch (HttpRequestException)
        {
            return new List<Item>();
        }
        catch (TaskCanceledException)
        {
            return new List<Item>();
        }
        catch (Exception ex)
        {
            return new List<Item>();
        }
    }
}
