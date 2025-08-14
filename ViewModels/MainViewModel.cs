namespace SlowMauiApp.ViewModels;

/// <summary>
/// ViewModel responsible for managing and loading a collection of <see cref="Item"/> objects.
/// </summary>
public partial class MainViewModel : ObservableRecipient
{
    private readonly IItemService _itemService;
    private readonly IItemRepository _itemRepository;

    /// <summary>
    /// Gets or sets the collection of items displayed in the view.
    /// </summary>
    [ObservableProperty]
    private ObservableCollection<Item> _items;

    /// <summary>
    /// Initializes a new instance of the <see cref="MainViewModel"/> class.
    /// </summary>
    public MainViewModel()
    {
        _itemService = ServiceHelper.GetRequiredService<ItemService>();
        _itemRepository = ServiceHelper.GetRequiredService<ItemRepository>();
        MainThread.InvokeOnMainThreadAsync(async () => { await LoadItemsAsync(); });
    }

    /// <summary>
    /// Loads items asynchronously from the service or repository.
    /// </summary>
    public async Task LoadItemsAsync()
    {
        var result = await _itemService.GetItemsAsync();
        if (result.Count == 0)
        {
            result = await _itemRepository.GetItemsAsync();
        }
        Items = new ObservableCollection<Item>(result);
    }
}
