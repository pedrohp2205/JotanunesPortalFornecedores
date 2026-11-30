using Jotanunes.Domain.Entities;
using Jotanunes.Domain.Enums;
using Jotanunes.Domain.Filters;
using Jotanunes.Domain.Interfaces;
using Jotanunes.Domain.Pagination;
using Jotanunes.Infra.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Jotanunes.Infra.Data.Repositories;

public class SupplyRequestRepository : GenericRepository<SupplyRequest>, ISupplyRequestRepository
{
    private readonly ApplicationDbContext _context;

    public SupplyRequestRepository(ApplicationDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<PageList<SupplyRequest>> Get(PageParams pageParams, SupplyRequestFilter filter)
    {
        var query = ApplyFilter(filter);

        var totalCount = await query.CountAsync();

        var items = await Order(query, filter)
                            .Skip((pageParams.PageNumber - 1) * pageParams.PageSize)
                            .Take(pageParams.PageSize)
                            .ToListAsync();

        return new PageList<SupplyRequest>(items, totalCount, pageParams.PageNumber, pageParams.PageSize);
    }

    public async Task<List<SupplyRequest>> GetAll(SupplyRequestFilter filter, bool activeOnly = false)
    {
        var query = ApplyFilter(filter);

        if (activeOnly)
        {
            query = query.Where(sr => sr.Status == SupplyRequestStatus.Open || sr.Status == SupplyRequestStatus.InProgress);
        }

        return await Order(query, filter).ToListAsync();
    }

    public async Task<SupplyRequest?> GetById(long id)
    {
        return await _context.SupplyRequests
                                .Include(sr => sr.Company)
                                .Include(sr => sr.WorkSite)
                                .Include(sr => sr.RequiredDocuments)
                                .FirstOrDefaultAsync(sr => sr.Id == id);
    }

    public async Task<List<DocumentRequirement>> GetRequirements(IReadOnlyCollection<long> supplyRequestIds)
    {
        return await _context.DocumentRequirements
                                .AsNoTracking()
                                .Where(r => supplyRequestIds.Contains(r.SupplyRequestId))
                                .ToListAsync();
    }

    // Indica se há solicitação ativa da empresa em algum dos tipos informados (aceita flags).
    public async Task<bool> HasActive(long companyId, SupplierType supplierTypes)
    {
        return await _context.SupplyRequests
                                .AnyAsync(sr => sr.CompanyId == companyId
                                             && (sr.SupplierType & supplierTypes) != 0
                                             && (sr.Status == SupplyRequestStatus.Open || sr.Status == SupplyRequestStatus.InProgress));
    }

    public async Task<bool> ActiveExists(long companyId, long workSiteId, SupplierType supplierType)
    {
        return await _context.SupplyRequests
                                .AnyAsync(sr => sr.CompanyId == companyId
                                             && sr.WorkSiteId == workSiteId
                                             && sr.SupplierType == supplierType
                                             && (sr.Status == SupplyRequestStatus.Open || sr.Status == SupplyRequestStatus.InProgress));
    }

    private IQueryable<SupplyRequest> ApplyFilter(SupplyRequestFilter filter)
    {
        var query = _context.SupplyRequests
                                .AsNoTracking()
                                .Include(sr => sr.Company)
                                .Include(sr => sr.WorkSite)
                                // O Include descarta da página as solicitações de empresa ou obra excluída, mas o
                                // Count ignora Includes. Com a condição explícita, os dois usam o mesmo conjunto.
                                .Where(sr => sr.Company.DeletedAt == null && sr.WorkSite.DeletedAt == null);

        if (filter.CompanyId.HasValue)
        {
            query = query.Where(sr => sr.CompanyId == filter.CompanyId.Value);
        }

        if (filter.WorkSiteId.HasValue)
        {
            query = query.Where(sr => sr.WorkSiteId == filter.WorkSiteId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.CompanyName))
        {
            var companyName = filter.CompanyName.ToLower();
            query = query.Where(sr => sr.Company.CorporateName.ToLower().Contains(companyName)
                                   || sr.Company.TradeName.ToLower().Contains(companyName));
        }

        if (!string.IsNullOrWhiteSpace(filter.WorkSiteName))
        {
            var workSiteName = filter.WorkSiteName.ToLower();
            query = query.Where(sr => sr.WorkSite.Name.ToLower().Contains(workSiteName));
        }

        if (filter.SupplierType.HasValue)
        {
            query = query.Where(sr => sr.SupplierType == filter.SupplierType.Value);
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(sr => sr.Status == filter.Status.Value);
        }

        return query;
    }

    private static IQueryable<SupplyRequest> Order(IQueryable<SupplyRequest> query, SupplyRequestFilter filter)
    {
        bool descending = filter.OrderDirection == OrderDirection.Descending;

        IOrderedQueryable<SupplyRequest> ordered = filter.OrderBy switch
        {
            SupplyRequestOrderBy.CreatedAt => descending ? query.OrderByDescending(sr => sr.CreatedAt) : query.OrderBy(sr => sr.CreatedAt),
            SupplyRequestOrderBy.UpdatedAt => descending ? query.OrderByDescending(sr => sr.UpdatedAt) : query.OrderBy(sr => sr.UpdatedAt),
            SupplyRequestOrderBy.CompanyName => descending ? query.OrderByDescending(sr => sr.Company.CorporateName) : query.OrderBy(sr => sr.Company.CorporateName),
            SupplyRequestOrderBy.WorkSiteName => descending ? query.OrderByDescending(sr => sr.WorkSite.Name) : query.OrderBy(sr => sr.WorkSite.Name),
            SupplyRequestOrderBy.SupplierType => descending ? query.OrderByDescending(sr => sr.SupplierType) : query.OrderBy(sr => sr.SupplierType),
            SupplyRequestOrderBy.Status => descending ? query.OrderByDescending(sr => sr.Status) : query.OrderBy(sr => sr.Status),
            _ => descending
                ? query.OrderByDescending(sr => sr.WorkSite.Name).ThenByDescending(sr => sr.Company.CorporateName).ThenByDescending(sr => sr.SupplierType)
                : query.OrderBy(sr => sr.WorkSite.Name).ThenBy(sr => sr.Company.CorporateName).ThenBy(sr => sr.SupplierType)
        };

        return ordered.ThenBy(sr => sr.Id);
    }
}
