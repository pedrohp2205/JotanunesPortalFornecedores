using Jotanunes.Application.DTOs.WorkSites;
using Jotanunes.Domain.Filters;

namespace Jotanunes.Application.Interfaces;

public interface IWorkSiteService
{
    Task<List<WorkSiteDto>> Get(WorkSiteFilter filter);
    Task<WorkSiteDto> GetById(long id);
    Task<WorkSiteDto> Create(WorkSiteCreateDto model, Stream? image = null);
    Task<WorkSiteDto> Update(long id, WorkSiteUpdateDto model);
    Task<WorkSiteDto> Delete(long id);
    Task<WorkSiteImageDto> GetImage(long id);
    Task<WorkSiteDto> SetImage(long id, Stream image);
    Task<WorkSiteDto> RemoveImage(long id);
}
