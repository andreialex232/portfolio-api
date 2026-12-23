using System.ComponentModel.DataAnnotations;

namespace PortfolioApi.Models;

public record CreateItemRequest(
    [Required] string Title,
    [Required] string Description,
    [Required] string ShortDescription,
    [Required] string[] TechnologiesUsed,
    string? LiveUrl,
    [Required] string GithubUrl,
    [Required] string PreviewUrl);