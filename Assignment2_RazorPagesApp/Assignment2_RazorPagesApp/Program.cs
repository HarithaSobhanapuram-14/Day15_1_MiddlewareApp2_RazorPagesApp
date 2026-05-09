var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Services.AddSingleton<ItemService>();

var app = builder.Build();

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.MapRazorPages();

app.Run();

public class ItemService
{
    public List<string> Items { get; set; } = new List<string>
    {
        "Laptop",
        "Mobile",
        "Keyboard"
    };
}
