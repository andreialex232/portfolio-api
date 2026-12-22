using System.ComponentModel.DataAnnotations;
using PortfolioApi.Services;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddValidation();
builder.Services.AddSingleton<IItemService, ItemService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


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

