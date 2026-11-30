using Jotanunes.Application.DTOs.WorkSites;

namespace Jotanunes.API.Internal.Models;

public class WorkSiteCreateForm : WorkSiteCreateDto
{
    public IFormFile? Image { get; set; }
}
