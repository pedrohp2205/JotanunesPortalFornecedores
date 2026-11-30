using Jotanunes.Domain.Enums;

namespace Jotanunes.Domain.Filters;

public class CompanyFilter
{
    public string CorporateName { get; set; } = string.Empty;
    public string TradeName { get; set; } = string.Empty;
    public string Cnpj { get; set; } = string.Empty;
    public CompanyStatus? Status { get; set; }
    public SupplierType? SupplierType { get; set; }
    public long? WorkSiteId { get; set; }
    public CompanyOrderBy? OrderBy { get; set; }
    public OrderDirection? OrderDirection { get; set; }
}
