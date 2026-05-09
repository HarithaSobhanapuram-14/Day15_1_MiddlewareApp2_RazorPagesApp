var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Force HTTPS
app.UseHttpsRedirection();

// Custom error page
app.UseExceptionHandler("/error");

// Content Security Policy
app.Use(async (context, next) =>
{
    context.Response.Headers.Add(
        "Content-Security-Policy",
        "default-src 'self'; script-src 'self'; style-src 'self';"
    );

    await next();
});

// Logging middleware
app.Use(async (context, next) =>
{
    Console.WriteLine($"Incoming Request: {context.Request.Method} {context.Request.Path}");

    await next();

    Console.WriteLine($"Response Status Code: {context.Response.StatusCode}");
});

// Serve static files from wwwroot
app.UseStaticFiles();

app.MapGet("/", context =>
{
    context.Response.Redirect("/index.html");
    return Task.CompletedTask;
});

app.MapGet("/error", async context =>
{
    context.Response.ContentType = "text/html";
    await context.Response.WriteAsync("<h1>Something went wrong. Please try again later.</h1>");
});

app.Run();