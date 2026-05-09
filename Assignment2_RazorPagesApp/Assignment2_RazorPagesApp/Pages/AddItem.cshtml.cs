using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class AddItemModel : PageModel
{
    private readonly ItemService _itemService;

    public AddItemModel(ItemService itemService)
    {
        _itemService = itemService;
    }

    [BindProperty]
    public string ItemName { get; set; } = string.Empty;

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        if (!string.IsNullOrWhiteSpace(ItemName))
        {
            _itemService.Items.Add(ItemName);
        }

        return RedirectToPage("/Items");
    }
}
