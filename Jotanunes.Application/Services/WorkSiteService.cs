using AutoMapper;
using Jotanunes.Application.DTOs.WorkSites;
using Jotanunes.Application.Interfaces;
using Jotanunes.Domain.Entities;
using Jotanunes.Domain.Filters;
using Jotanunes.Domain.Interfaces;

namespace Jotanunes.Application.Services;

public class WorkSiteService : IWorkSiteService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDocumentStorageService _storageService;

    public WorkSiteService(IMapper mapper, IUnitOfWork unitOfWork, IDocumentStorageService storageService)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
        _storageService = storageService;
    }

    public async Task<List<WorkSiteDto>> Get(WorkSiteFilter filter)
    {
        var workSites = await _unitOfWork.WorkSiteRepository.Get(filter);
        return _mapper.Map<List<WorkSiteDto>>(workSites);
    }

    public async Task<WorkSiteDto> GetById(long id)
    {
        var workSite = await GetExistingWorkSite(id);
        return _mapper.Map<WorkSiteDto>(workSite);
    }

    public async Task<WorkSiteDto> Create(WorkSiteCreateDto model, Stream? image = null)
    {
        var workSite = new WorkSite(model.Name, model.RenewalPeriodDays);

        if (image is not null)
        {
            await UploadImage(workSite, image);
        }

        _unitOfWork.WorkSiteRepository.Add(workSite);
        await SaveOrDiscardImage(image is null ? null : workSite.ImageStorageKey);

        return _mapper.Map<WorkSiteDto>(workSite);
    }

    public async Task<WorkSiteDto> Update(long id, WorkSiteUpdateDto model)
    {
        var workSite = await GetExistingWorkSite(id);

        // Sem Repository.Update: ele regravaria todas as colunas e poderia desfazer uma troca de imagem
        // simultânea. A entidade é rastreada, então só o que mudou vai para o banco.
        workSite.Update(model.Name, model.RenewalPeriodDays);

        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<WorkSiteDto>(workSite);
    }

    public async Task<WorkSiteDto> Delete(long id)
    {
        var workSite = await GetExistingWorkSite(id);

        _unitOfWork.WorkSiteRepository.Delete(workSite);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<WorkSiteDto>(workSite);
    }

    public async Task<WorkSiteImageDto> GetImage(long id)
    {
        var workSite = await GetExistingWorkSite(id);
        EnsureHasImage(workSite);

        return new WorkSiteImageDto
        {
            Content = await _storageService.DownloadAsync(workSite.ImageStorageKey!),
            ContentType = workSite.ImageContentType!
        };
    }

    public async Task<WorkSiteDto> SetImage(long id, Stream image)
    {
        var workSite = await GetExistingWorkSite(id);
        var previousKey = workSite.ImageStorageKey;

        await UploadImage(workSite, image);

        await SaveOrDiscardImage(workSite.ImageStorageKey);

        // A imagem antiga só sai do bucket depois que a nova está gravada no banco.
        if (previousKey is not null)
        {
            await TryDeleteStoredImage(previousKey);
        }

        return _mapper.Map<WorkSiteDto>(workSite);
    }

    public async Task<WorkSiteDto> RemoveImage(long id)
    {
        var workSite = await GetExistingWorkSite(id);
        EnsureHasImage(workSite);

        var storageKey = workSite.ImageStorageKey!;
        workSite.RemoveImage();

        await _unitOfWork.SaveChangesAsync();

        await TryDeleteStoredImage(storageKey);

        return _mapper.Map<WorkSiteDto>(workSite);
    }

    private async Task UploadImage(WorkSite workSite, Stream image)
    {
        var contentType = await WorkSiteImageInspector.Inspect(image);
        var storageKey = $"work-sites/images/{Guid.NewGuid()}";

        await _storageService.UploadAsync(storageKey, image, contentType);

        workSite.SetImage(storageKey, contentType);
    }

    // Se o banco falhar, apaga a imagem recém-enviada para não deixar arquivo sem dono no bucket.
    private async Task SaveOrDiscardImage(string? uploadedKey)
    {
        try
        {
            await _unitOfWork.SaveChangesAsync();
        }
        catch when (uploadedKey is not null)
        {
            await TryDeleteStoredImage(uploadedKey);
            throw;
        }
    }

    private async Task TryDeleteStoredImage(string storageKey)
    {
        try
        {
            await _storageService.DeleteAsync(storageKey);
        }
        catch
        {
        }
    }

    private static void EnsureHasImage(WorkSite workSite)
    {
        if (workSite.ImageStorageKey is null)
        {
            throw new KeyNotFoundException("Obra não possui imagem cadastrada");
        }
    }

    private async Task<WorkSite> GetExistingWorkSite(long id)
    {
        var workSite = await _unitOfWork.WorkSiteRepository.GetById(id);
        if (workSite is null)
        {
            throw new KeyNotFoundException("Obra não encontrada");
        }

        return workSite;
    }
}
