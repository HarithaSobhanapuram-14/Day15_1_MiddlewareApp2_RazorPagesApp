using Microsoft.AspNetCore.Mvc.RazorPages;

public class ItemsModel : PageModel
{
    private readonly ItemService _itemService;

    public ItemsModel(ItemService itemService)
    {
        _itemService = itemService;
    }

    public List<string> Items { get; set; } = new();

    public void OnGet()
    {
        Items = _itemService.Items;
    }
}
