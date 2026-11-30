namespace Jotanunes.Application.DTOs.WorkSites;

public class WorkSiteDto
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int RenewalPeriodDays { get; set; }

    // Caminho relativo à API interna; nulo quando a obra não tem imagem.
    public string? ImageUrl { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
