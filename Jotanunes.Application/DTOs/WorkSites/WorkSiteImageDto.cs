namespace Jotanunes.Application.DTOs.WorkSites;

public class WorkSiteImageDto
{
    public Stream Content { get; set; } = null!;
    public string ContentType { get; set; } = string.Empty;
}
