using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddValidation();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

List<PortfolioItem> items = new List<PortfolioItem>();
int nextId = 3;
items.Add(new PortfolioItem(
    1,
    "My first site",
    "A longer description of the project.",
    "A short one.",
    new string[] { "HTML", "CSS", "JavaScript" },
    null,
    "https://github.com/yourname/first-site",
    "/images/first-site.png"
));

items.Add(new PortfolioItem(
    2,
    "My second site",
    "A longer description of the project.",
    "A short one.",
    new string[] { "HTML", "CSS", "JavaScript" },
    "https://test.com",
    "https://github.com/yourname/second-site",
    "/images/second-site.png"
));

// Get
app.MapGet("/items", () =>
{
    return items;
});

app.MapGet("/items/{id:int}", (int id) =>
{
    PortfolioItem? found = items.FirstOrDefault(p => p.Id == id);
    if (found == null) return Results.NotFound();
    return Results.Ok(found);
});

// Post
app.MapPost("/items", (CreateItemRequest request) =>
{
    PortfolioItem newItem = new PortfolioItem(
        nextId,
        request.Title,
        request.Description,
        request.ShortDescription,
        request.TechnologiesUsed,
        request.LiveUrl,
        request.GithubUrl,
        request.PreviewUrl
    );
    items.Add(newItem);
    nextId++;

    return Results.Created("/items/" + newItem.Id, newItem);
});

// Delete
app.MapDelete("/items/{id:int}", (int id) =>
{
    PortfolioItem? found = items.FirstOrDefault(p => p.Id == id);
    if(found != null)
    {
        items.Remove(found);
        return Results.NoContent();
    } else
    {
        return Results.NotFound();
    }
});

// Put
app.MapPut("/items/{id:int}", (int id, CreateItemRequest request) =>
{
    PortfolioItem? found = items.FirstOrDefault(p => p.Id == id);
    if(found != null)
    {
        PortfolioItem newItem = new PortfolioItem(
            id,
            request.Title,
            request.Description,
            request.ShortDescription,
            request.TechnologiesUsed,
            request.LiveUrl,
            request.GithubUrl,
            request.PreviewUrl
        );
        int position = items.IndexOf(found);
        items[position] = newItem;
        return Results.Ok(items[position]);
    } else
    {
        return Results.NotFound();
    }
});

app.Run();

record PortfolioItem(
    int Id,
    string Title,
    string Description,
    string ShortDescription,
    string[] TechnologiesUsed,
    string? LiveUrl,
    string GithubUrl,
    string PreviewUrl);

public record CreateItemRequest(
    [Required] string Title,
    [Required] string Description,
    [Required] string ShortDescription,
    [Required] string[] TechnologiesUsed,
    string? LiveUrl,
    [Required] string GithubUrl,
    [Required] string PreviewUrl);