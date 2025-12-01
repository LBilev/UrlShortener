using Microsoft.EntityFrameworkCore;
using UrlShortener.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.MapPost("/shorten", async (AppDbContext db, string url) =>
{
    var code = Guid.NewGuid().ToString("N")[..6];

    var entry = new UrlMapping
    {
        Code = code,
        OriginalUrl = url
    };

    db.UrlMappings.Add(entry);
    await db.SaveChangesAsync();

    return Results.Ok(new { shortUrl = $"/go/{code}" });
});

app.MapGet("/go/{code}", async (AppDbContext db, string code) =>
{
    var result = await db.UrlMappings.FirstOrDefaultAsync(x => x.Code == code);

    return result is null
        ? Results.NotFound("Short URL not found.")
        : Results.Redirect(result.OriginalUrl);
});

app.UseStaticFiles();
app.MapFallbackToFile("index.html");

app.Run();
