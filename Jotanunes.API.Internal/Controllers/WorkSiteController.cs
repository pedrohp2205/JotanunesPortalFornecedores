using Jotanunes.API.Internal.Models;
using Jotanunes.Application.DTOs.WorkSites;
using Jotanunes.Application.Interfaces;
using Jotanunes.Application.Services;
using Jotanunes.Domain.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Jotanunes.API.Internal.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkSiteController(IWorkSiteService workSiteService) : ControllerBase
{
    // Folga para os demais campos do formulário.
    private const long MaxRequestBytes = WorkSiteImageInspector.MaxFileSizeBytes + 1024 * 1024;

    [HttpGet]
    public async Task<ActionResult<List<WorkSiteDto>>> Get([FromQuery] WorkSiteFilter filter)
    {
        var result = await workSiteService.Get(filter);
        return Ok(result);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<WorkSiteDto>> GetById(long id)
    {
        var workSite = await workSiteService.GetById(id);
        return Ok(workSite);
    }

    [HttpPost]
    [Consumes("application/json")]
    public async Task<ActionResult<WorkSiteDto>> Create([FromBody] WorkSiteCreateDto workSiteDto)
    {
        var createdWorkSite = await workSiteService.Create(workSiteDto);
        return Ok(createdWorkSite);
    }

    // Mesma rota do cadastro em JSON; o Content-Type da requisição define qual das duas atende.
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxRequestBytes)]
    public async Task<ActionResult<WorkSiteDto>> CreateWithImage([FromForm] WorkSiteCreateForm form)
    {
        await using var image = form.Image?.OpenReadStream();

        var createdWorkSite = await workSiteService.Create(form, image);
        return Ok(createdWorkSite);
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<WorkSiteDto>> Update(long id, [FromBody] WorkSiteUpdateDto workSiteDto)
    {
        var updatedWorkSite = await workSiteService.Update(id, workSiteDto);
        return Ok(updatedWorkSite);
    }

    [HttpDelete("{id:long}")]
    public async Task<ActionResult<WorkSiteDto>> Delete(long id)
    {
        var deletedWorkSite = await workSiteService.Delete(id);
        return Ok(deletedWorkSite);
    }

    [HttpGet("{id:long}/image")]
    public async Task<IActionResult> GetImage(long id)
    {
        var image = await workSiteService.GetImage(id);
        return File(image.Content, image.ContentType);
    }

    [HttpPut("{id:long}/image")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxRequestBytes)]
    public async Task<ActionResult<WorkSiteDto>> SetImage(long id, [FromForm] WorkSiteImageForm form)
    {
        await using var image = form.Image.OpenReadStream();

        var workSite = await workSiteService.SetImage(id, image);
        return Ok(workSite);
    }

    [HttpDelete("{id:long}/image")]
    public async Task<ActionResult<WorkSiteDto>> RemoveImage(long id)
    {
        var workSite = await workSiteService.RemoveImage(id);
        return Ok(workSite);
    }
}
