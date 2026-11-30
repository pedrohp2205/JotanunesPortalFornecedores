using AutoMapper;
using Jotanunes.Application.DTOs.Analysis;
using Jotanunes.Application.DTOs.Auth;
using Jotanunes.Application.DTOs.Companies;
using Jotanunes.Application.DTOs.Compliance;
using Jotanunes.Application.DTOs.DocumentTypes;
using Jotanunes.Application.DTOs.Documents;
using Jotanunes.Application.DTOs.SupplyRequests;
using Jotanunes.Application.DTOs.Users;
using Jotanunes.Application.DTOs.Workers;
using Jotanunes.Application.DTOs.WorkSites;
using Jotanunes.Domain.Entities;
using Jotanunes.Domain.Enums;
using Jotanunes.Domain.Validation;

namespace Jotanunes.Application.DTOs.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Address, AddressDto>();

        CreateMap<Company, CompanyDto>()
            .ForMember(dest => dest.FormattedCnpj, opt => opt.MapFrom(src => Cnpj.Format(src.Cnpj)))
            .ForMember(dest => dest.StatusDescription, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.SupplierTypeDescription, opt => opt.MapFrom(src => DescribeSupplierType(src.SupplierType)));

        CreateMap<SupplierUser, SupplierUserDto>();

        CreateMap<SupplierUser, AuthenticatedUserDto>()
            .ForMember(dest => dest.CompanyCorporateName, opt => opt.MapFrom(src => src.Company.CorporateName))
            .ForMember(dest => dest.CompanyCnpj, opt => opt.MapFrom(src => src.Company.Cnpj));

        CreateMap<WorkSite, WorkSiteDto>()
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => BuildImageUrl(src)));

        CreateMap<SupplyRequest, SupplyRequestDto>()
            .ForMember(dest => dest.CompanyCorporateName, opt => opt.MapFrom(src => src.Company.CorporateName))
            .ForMember(dest => dest.CompanyTradeName, opt => opt.MapFrom(src => src.Company.TradeName))
            .ForMember(dest => dest.CompanyFormattedCnpj, opt => opt.MapFrom(src => Cnpj.Format(src.Company.Cnpj)))
            .ForMember(dest => dest.WorkSiteName, opt => opt.MapFrom(src => src.WorkSite.Name))
            .ForMember(dest => dest.RenewalPeriodDays, opt => opt.MapFrom(src => src.WorkSite.RenewalPeriodDays))
            .ForMember(dest => dest.SupplierTypeDescription, opt => opt.MapFrom(src => DescribeSupplierType(src.SupplierType)))
            .ForMember(dest => dest.StatusDescription, opt => opt.MapFrom(src => src.Status.ToString()));

        CreateMap<DocumentType, SupplierDocumentTypeDto>()
            .ForMember(dest => dest.CategoryDescription, opt => opt.MapFrom(src => src.Category.ToString()))
            .ForMember(dest => dest.AppliesToDescription, opt => opt.MapFrom(src => DescribeSupplierType(src.AppliesTo)))
            .ForMember(dest => dest.SubjectDescription, opt => opt.MapFrom(src => src.Subject.ToString()));

        CreateMap<DocumentType, DocumentTypeDto>()
            .ForMember(dest => dest.CategoryDescription, opt => opt.MapFrom(src => src.Category.ToString()))
            .ForMember(dest => dest.AppliesToDescription, opt => opt.MapFrom(src => DescribeSupplierType(src.AppliesTo)))
            .ForMember(dest => dest.SubjectDescription, opt => opt.MapFrom(src => src.Subject.ToString()));

        CreateMap<Document, DocumentDto>()
            .ForMember(dest => dest.CompanyCorporateName, opt => opt.MapFrom(src => src.Company.CorporateName))
            .ForMember(dest => dest.WorkSiteId, opt => opt.MapFrom(src => src.SupplyRequest != null ? src.SupplyRequest.WorkSiteId : (long?)null))
            .ForMember(dest => dest.WorkSiteName, opt => opt.MapFrom(src => src.SupplyRequest != null ? src.SupplyRequest.WorkSite.Name : null))
            .ForMember(dest => dest.DocumentTypeCode, opt => opt.MapFrom(src => src.DocumentType.Code))
            .ForMember(dest => dest.DocumentTypeName, opt => opt.MapFrom(src => src.DocumentType.Name))
            .ForMember(dest => dest.UploadedByName, opt => opt.MapFrom(src => src.UploadedBySupplierUser.Name))
            .ForMember(dest => dest.WorkerName, opt => opt.MapFrom(src => src.Worker != null ? src.Worker.Name : null))
            .ForMember(dest => dest.WorkerCpf, opt => opt.MapFrom(src => src.Worker != null ? src.Worker.Cpf : null))
            .ForMember(dest => dest.StatusDescription, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.UploadWarning, opt => opt.MapFrom(src =>
                src.Status == DocumentStatus.Pending && src.Analysis != null && src.Analysis.FoundWrongDocument
                    ? "Não conseguimos identificar este arquivo como \"" + src.DocumentType.Name + "\". Confira se enviou o documento certo; se não for, envie o documento correto."
                    : null));

        CreateMap<Worker, WorkerDto>()
            .ForMember(dest => dest.CompanyCorporateName, opt => opt.MapFrom(src => src.Company.CorporateName))
            .ForMember(dest => dest.FormattedCpf, opt => opt.MapFrom(src => Cpf.Format(src.Cpf)));

        CreateMap<WorkerAllocation, WorkerAllocationDto>()
            .ForMember(dest => dest.WorkerName, opt => opt.MapFrom(src => src.Worker.Name))
            .ForMember(dest => dest.WorkerCpf, opt => opt.MapFrom(src => src.Worker.Cpf))
            .ForMember(dest => dest.WorkerFormattedCpf, opt => opt.MapFrom(src => Cpf.Format(src.Worker.Cpf)))
            .ForMember(dest => dest.WorkerActive, opt => opt.MapFrom(src => src.Worker.Active));

        CreateMap<ExtractedField, ExtractedFieldDto>();

        CreateMap<AnalysisFinding, AnalysisFindingDto>()
            .ForMember(dest => dest.SeverityDescription, opt => opt.MapFrom(src => src.Severity.ToString()));

        CreateMap<Document, InternalDocumentDto>()
            .IncludeBase<Document, DocumentDto>();

        CreateMap<DocumentAnalysis, DocumentAnalysisSummaryDto>()
            .ForMember(dest => dest.StatusDescription, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.VerdictDescription, opt => opt.MapFrom(src => src.Verdict != null ? src.Verdict.ToString() : null))
            .ForMember(dest => dest.BlockingCount, opt => opt.MapFrom(src => src.Findings.Count(f => f.Severity == FindingSeverity.Blocking)))
            .ForMember(dest => dest.WarningCount, opt => opt.MapFrom(src => src.Findings.Count(f => f.Severity == FindingSeverity.Warning)));

        CreateMap<PeriodComplianceReport, PeriodComplianceReportDto>()
            .ForMember(dest => dest.StatusDescription, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.VerdictDescription, opt => opt.MapFrom(src => src.Verdict != null ? src.Verdict.ToString() : null));

        CreateMap<DocumentAnalysis, DocumentAnalysisDto>()
            .ForMember(dest => dest.StatusDescription, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.VerdictDescription, opt => opt.MapFrom(src => src.Verdict != null ? src.Verdict.ToString() : null))
            .ForMember(dest => dest.EngineDescription, opt => opt.MapFrom(src => src.Engine != null ? src.Engine.ToString() : null));
    }

    // O "v" muda a cada imagem enviada, para o navegador não reaproveitar a anterior.
    private static string? BuildImageUrl(WorkSite workSite)
    {
        return workSite.ImageStorageKey is null
            ? null
            : $"/api/WorkSite/{workSite.Id}/image?v={workSite.ImageStorageKey.Split('/')[^1]}";
    }

    // Mantém o texto que a API já devolvia para a combinação, sem expor o nome Both ao front.
    private static string DescribeSupplierType(SupplierType type)
    {
        return type == SupplierType.Both ? "Material, ManpowerLabor" : type.ToString();
    }
}
