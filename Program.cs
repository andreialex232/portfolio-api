var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

List<PortfolioItem> items = new List<PortfolioItem>();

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

app.MapGet("/items", () =>
{
    return items;
});

app.MapGet("/items/{id:int}", (int id) =>
{
    PortfolioItem? found = items.FirstOrDefault(p => p.Id == id);

    if (found == null)
    {
        return Results.NotFound();
    }

    return Results.Ok(found);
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