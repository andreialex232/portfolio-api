using System.Diagnostics;
using PortfolioApi.Endpoints;
using PortfolioApi.Extensions;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddValidation();
builder.Services.AddItemServices();
builder.Services.AddFrontendCors(builder.Configuration);
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.Use(async (context, next) =>
{
    var sw = Stopwatch.StartNew();
    await next();
    sw.Stop();
    app.Logger.LogInformation("{Method} {Path} took {Ms} ms", context.Request.Method, context.Request.Path, sw.ElapsedMilliseconds);
});
app.UseCors(CorsPolicies.Frontend);
app.MapItemEndpoints();
app.Run();





