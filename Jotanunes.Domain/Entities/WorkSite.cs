using Jotanunes.Domain.Exceptions;

namespace Jotanunes.Domain.Entities;

public class WorkSite : BaseEntity
{
    public const int DefaultRenewalPeriodDays = 30;

    public string Name { get; private set; } = string.Empty;
    public int RenewalPeriodDays { get; private set; }
    public string? ImageStorageKey { get; private set; }
    public string? ImageContentType { get; private set; }
    public List<SupplyRequest> SupplyRequests { get; private set; } = [];

    protected WorkSite() { }

    public WorkSite(string name, int renewalPeriodDays = DefaultRenewalPeriodDays)
    {
        Validate(name, renewalPeriodDays);

        Name = name.Trim();
        RenewalPeriodDays = renewalPeriodDays;
    }

    public void Update(string name, int renewalPeriodDays)
    {
        Validate(name, renewalPeriodDays);

        Name = name.Trim();
        RenewalPeriodDays = renewalPeriodDays;
    }

    public void SetImage(string storageKey, string contentType)
    {
        JotanunesException.When(string.IsNullOrWhiteSpace(storageKey), "Chave de armazenamento da imagem é obrigatória.");
        JotanunesException.When(string.IsNullOrWhiteSpace(contentType), "Formato da imagem é obrigatório.");

        ImageStorageKey = storageKey;
        ImageContentType = contentType;
    }

    public void RemoveImage()
    {
        ImageStorageKey = null;
        ImageContentType = null;
    }

    public (DateOnly Start, DateOnly End) GetCurrentPeriod(DateOnly referenceDate)
    {
        var lastDayOfMonth = DateTime.DaysInMonth(referenceDate.Year, referenceDate.Month);

        if (RenewalPeriodDays <= 15)
        {
            return referenceDate.Day <= 15
                ? (new DateOnly(referenceDate.Year, referenceDate.Month, 1), new DateOnly(referenceDate.Year, referenceDate.Month, 15))
                : (new DateOnly(referenceDate.Year, referenceDate.Month, 16), new DateOnly(referenceDate.Year, referenceDate.Month, lastDayOfMonth));
        }

        return (new DateOnly(referenceDate.Year, referenceDate.Month, 1), new DateOnly(referenceDate.Year, referenceDate.Month, lastDayOfMonth));
    }

    private static void Validate(string name, int renewalPeriodDays)
    {
        JotanunesException.When(string.IsNullOrWhiteSpace(name), "Nome da obra não pode ser vazio.");
        JotanunesException.When(renewalPeriodDays <= 0, "Período de renovação deve ser maior que zero.");
    }
}
