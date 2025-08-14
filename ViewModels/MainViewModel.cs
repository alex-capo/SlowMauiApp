namespace SlowMauiApp.ViewModels;

public partial class MainViewModel : ObservableRecipient
{
    private readonly IItemService _itemService;

    private readonly IItemRepository _itemRepository;

    [ObservableProperty]
    private ObservableCollection<Item> _items;

    public MainViewModel()
    {
        _itemService = ServiceHelper.GetRequiredService<ItemService>();
        _itemRepository = ServiceHelper.GetRequiredService<ItemRepository>();
        MainThread.InvokeOnMainThreadAsync(async () => { await LoadItemsAsync(); });
    }

    public async Task LoadItemsAsync()
    {
        var result = await _itemService.GetItemsAsync();
        if(result.Count == 0)
        {
            result = await _itemRepository.GetItemsAsync();
        }
        Items = new ObservableCollection<Item>(result);
    }
}
