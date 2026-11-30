using Microsoft.EntityFrameworkCore;
using Jotanunes.Internal.BddTests.Drivers;
using Jotanunes.Internal.BddTests.Support.Contexts;
using Jotanunes.Internal.BddTests.Support.Fixtures;

namespace Jotanunes.Internal.BddTests.StepDefinitions.Shared;

[Binding]
internal class SupplyRequestStepDefinitions(
    DatabaseFixture databaseFixture,
    CompanyGivenContext companyCtx,
    WorkSiteGivenContext workSiteCtx,
    SupplyRequestGivenContext supplyRequestCtx)
{
    [Given(@"^que existe uma solicitação de (material|mão de obra) (aberta|concluída|cancelada) para a empresa e a obra cadastradas$")]
    public async Task DadoQueExisteUmaSolicitacaoParaAEmpresaEAObraCadastradas(string tipoFornecimento, string situacao)
    {
        var idEmpresa = companyCtx.IdEmpresaCadastrada
            ?? throw new InvalidOperationException(
                "Nenhuma empresa foi cadastrada - execute o Given 'que existe uma empresa cadastrada com CNPJ ...' antes.");
        var idObra = workSiteCtx.IdObraCadastrada
            ?? throw new InvalidOperationException(
                "Nenhuma obra foi cadastrada - execute o Given 'que existe uma obra cadastrada' antes.");

        supplyRequestCtx.IdSolicitacaoCadastrada = await CadastrarSolicitacaoAsync(idEmpresa, idObra, tipoFornecimento, situacao);
    }

    [Given(@"^que existe uma solicitação de (material|mão de obra) (aberta|concluída|cancelada) para a empresa cadastrada e a outra obra$")]
    public async Task DadoQueExisteUmaSolicitacaoParaAEmpresaCadastradaEAOutraObra(string tipoFornecimento, string situacao)
    {
        await CadastrarSolicitacaoAsync(
            companyCtx.IdEmpresaCadastrada!.Value, workSiteCtx.IdOutraObraCadastrada!.Value, tipoFornecimento, situacao);
    }

    [Given(@"^que existe uma solicitação de (material|mão de obra) (aberta|concluída|cancelada) para a outra empresa e a obra cadastrada$")]
    public async Task DadoQueExisteUmaSolicitacaoParaAOutraEmpresaEAObraCadastrada(string tipoFornecimento, string situacao)
    {
        await CadastrarSolicitacaoAsync(
            companyCtx.IdOutraEmpresaCadastrada!.Value, workSiteCtx.IdObraCadastrada!.Value, tipoFornecimento, situacao);
    }

    private async Task<long> CadastrarSolicitacaoAsync(long idEmpresa, long idObra, string tipoFornecimento, string situacao)
    {
        await using var context = databaseFixture.CreateDbContext();

        var solicitacao = SupplyRequestDomainDriver.CriarSolicitacaoValida(idEmpresa, idObra, SupplyRequestDomainDriver.TipoFornecimento(tipoFornecimento));

        // Exige tudo que se aplica, que é o que o backfill gravou nas solicitações antigas.
        var tiposAplicaveis = await context.DocumentTypes
            .Where(t => t.Active && (t.AppliesTo & solicitacao.SupplierType) != 0)
            .ToListAsync();

        solicitacao.SetRequiredDocuments(tiposAplicaveis);
        if (situacao == "concluída")
        {
            solicitacao.Complete();
        }
        else if (situacao == "cancelada")
        {
            solicitacao.Cancel();
        }

        context.SupplyRequests.Add(solicitacao);
        await context.SaveChangesAsync();

        return solicitacao.Id;
    }
}
