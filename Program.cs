using PortfolioApi.Services;
using PortfolioApi.Endpoints;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddValidation();
builder.Services.AddSingleton<IItemService, ItemService>();
var origins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>()
    ?? throw new InvalidOperationException("Cors:Origins is missing from configuration");
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins(origins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("Frontend");
app.MapItemEndpoints();
app.Run();





