namespace PortfolioApi.Models;

record PortfolioItem(
    int Id,
    string Title,
    string Description,
    string ShortDescription,
    string[] TechnologiesUsed,
    string? LiveUrl,
    string GithubUrl,
    string PreviewUrl);