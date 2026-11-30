using System.ComponentModel.DataAnnotations;

namespace Jotanunes.API.Internal.Models;

public class WorkSiteImageForm
{
    [Required(ErrorMessage = "Imagem é obrigatória.")]
    public IFormFile Image { get; set; } = null!;
}
