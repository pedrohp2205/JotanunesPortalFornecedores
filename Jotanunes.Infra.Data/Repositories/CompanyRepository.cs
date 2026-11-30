using Jotanunes.Domain.Entities;
using Jotanunes.Domain.Enums;
using Jotanunes.Domain.Filters;
using Jotanunes.Domain.Interfaces;
using Jotanunes.Domain.Pagination;
using Jotanunes.Domain.Validation;
using Jotanunes.Infra.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Jotanunes.Infra.Data.Repositories;

public class CompanyRepository : GenericRepository<Company>, ICompanyRepository
{
    private readonly ApplicationDbContext _context;

    public CompanyRepository(ApplicationDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<PageList<Company>> Get(PageParams pageParams, CompanyFilter filter)
    {
        IQueryable<Company> query = _context.Companies.AsNoTracking();

        if (!string.IsNullOrEmpty(filter.CorporateName))
        {
            query = query.Where(c => c.CorporateName.ToLower().Contains(filter.CorporateName.ToLower()));
        }

        if (!string.IsNullOrEmpty(filter.TradeName))
        {
            query = query.Where(c => c.TradeName.ToLower().Contains(filter.TradeName.ToLower()));
        }

        if (!string.IsNullOrEmpty(filter.Cnpj))
        {
            var cnpj = Cnpj.Normalize(filter.Cnpj);
            query = query.Where(c => c.Cnpj.Contains(cnpj));
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(c => c.Status == filter.Status.Value);
        }

        if (filter.SupplierType.HasValue)
        {
            query = query.Where(c => (c.SupplierType & filter.SupplierType.Value) == filter.SupplierType.Value);
        }

        // RN18: fornecedor da obra é quem tem ao menos uma solicitação não cancelada nela.
        if (filter.WorkSiteId.HasValue)
        {
            query = query.Where(c => _context.SupplyRequests.Any(sr => sr.CompanyId == c.Id
                                                                    && sr.WorkSiteId == filter.WorkSiteId.Value
                                                                    && sr.WorkSite.DeletedAt == null
                                                                    && sr.Status != SupplyRequestStatus.Cancelled));
        }

        var totalCount = await query.CountAsync();

        var items = await Order(query, filter)
                            .Skip((pageParams.PageNumber - 1) * pageParams.PageSize)
                            .Take(pageParams.PageSize)
                            .ToListAsync();

        return new PageList<Company>(items, totalCount, pageParams.PageNumber, pageParams.PageSize);
    }

    public async Task<Company?> GetById(long id)
    {
        return await _context.Companies
                                .FirstOrDefaultAsync(c => c.Id == id);
    }
    
    public async Task<Company?> GetByIdWithUsers(long id)
    {
        return await _context.Companies
                                .Include(c => c.Users)
                                .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Company?> GetByCnpj(string cnpj)
    {
        var digits = Cnpj.Normalize(cnpj);
        return await _context.Companies
                                .FirstOrDefaultAsync(c => c.Cnpj == digits);
    }

    public async Task<bool> CnpjInUse(string cnpj, long? ignoreCompanyId = null)
    {
        var digits = Cnpj.Normalize(cnpj);
        return await _context.Companies
                                .AnyAsync(c => c.Cnpj == digits && (!ignoreCompanyId.HasValue || c.Id != ignoreCompanyId.Value));
    }

    private static IQueryable<Company> Order(IQueryable<Company> query, CompanyFilter filter)
    {
        bool descending = filter.OrderDirection == OrderDirection.Descending;

        IOrderedQueryable<Company> ordered = filter.OrderBy switch
        {
            CompanyOrderBy.CreatedAt => descending ? query.OrderByDescending(c => c.CreatedAt) : query.OrderBy(c => c.CreatedAt),
            CompanyOrderBy.UpdatedAt => descending ? query.OrderByDescending(c => c.UpdatedAt) : query.OrderBy(c => c.UpdatedAt),
            CompanyOrderBy.TradeName => descending ? query.OrderByDescending(c => c.TradeName) : query.OrderBy(c => c.TradeName),
            CompanyOrderBy.Cnpj => descending ? query.OrderByDescending(c => c.Cnpj) : query.OrderBy(c => c.Cnpj),
            CompanyOrderBy.Status => descending ? query.OrderByDescending(c => c.Status) : query.OrderBy(c => c.Status),
            _ => descending ? query.OrderByDescending(c => c.CorporateName) : query.OrderBy(c => c.CorporateName)
        };

        return ordered.ThenBy(c => c.Id);
    }
}
