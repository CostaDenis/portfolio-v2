using System.Net.Http.Json;

namespace portfolio_v2.Shared.Layout;

public class MenuService(HttpClient http)
{
    private Task<List<MenuItemDTO>>? _itemsTask;

    public Task<List<MenuItemDTO>> GetItemsAsync()
       => _itemsTask ??= LoadAsync();

    private async Task<List<MenuItemDTO>> LoadAsync()
        => await http.GetFromJsonAsync<List<MenuItemDTO>>("data/MenuItems.json") ?? [];
}