using AwesomeAssertions;

using Jotanunes.Application.DTOs.Companies;
using Jotanunes.Internal.BddTests.Support;
using Jotanunes.Internal.BddTests.Support.Contexts;
using Jotanunes.Internal.BddTests.Support.Fixtures.ApiClients;
using Jotanunes.Internal.BddTests.Support.Models;

namespace Jotanunes.Internal.BddTests.StepDefinitions.Api.CompanyTests;

[Binding]
internal class LeituraCompanyStepDefinitions(
    CompanyApiClientFixture companyFix,
    CompanyGivenContext companyCtx,
    WorkSiteGivenContext workSiteCtx)
{
    private PageListResponseDto<CompanyDto>? _empresas;
    private CompanyDto? _empresa;

    [When(@"eu listar as empresas filtrando pelo CNPJ ""(.*)""")]
    public async Task QuandoEuListarAsEmpresasFiltrandoPeloCnpj(string cnpj)
    {
        _empresas = await companyFix.GetAsync($"?cnpj={Uri.EscapeDataString(cnpj)}");
    }

    [When(@"eu listar as empresas ordenando por ""(.*)"" na direção ""(.*)""")]
    public async Task QuandoEuListarAsEmpresasOrdenandoPor(string campo, string direcao)
    {
        _empresas = await companyFix.GetAsync($"?orderBy={Uri.EscapeDataString(campo)}&orderDirection={Uri.EscapeDataString(direcao)}");
    }

    [When(@"^eu listar as empresas da obra cadastrada$")]
    public async Task QuandoEuListarAsEmpresasDaObraCadastrada()
    {
        _empresas = await companyFix.GetAsync($"?workSiteId={workSiteCtx.IdObraCadastrada}");
    }

    [When(@"^eu listar as empresas da obra cadastrada com os parâmetros ""(.*)""$")]
    public async Task QuandoEuListarAsEmpresasDaObraCadastradaComOsParametros(string parametros)
    {
        _empresas = await companyFix.GetAsync($"?workSiteId={workSiteCtx.IdObraCadastrada}{parametros}");
    }

    [When(@"^eu listar as empresas da outra obra$")]
    public async Task QuandoEuListarAsEmpresasDaOutraObra()
    {
        _empresas = await companyFix.GetAsync($"?workSiteId={workSiteCtx.IdOutraObraCadastrada}");
    }

    [When(@"eu consultar a empresa cadastrada")]
    public async Task QuandoEuConsultarAEmpresaCadastrada()
    {
        _empresa = await companyFix.GetByIdAsync(companyCtx.IdEmpresaCadastrada!.Value);
    }

    [When(@"eu consultar uma empresa inexistente")]
    public async Task QuandoEuConsultarUmaEmpresaInexistente()
    {
        await companyFix.GetByIdAsync(TestConstants.ID_INEXISTENTE);
    }

    [Then(@"a listagem de empresas contém apenas a empresa cadastrada")]
    public void EntaoAListagemDeEmpresasContemApenasAEmpresaCadastrada()
    {
        _empresas.Should().NotBeNull();
        _empresas!.Items.Select(e => e.Id).Should().ContainSingle()
            .Which.Should().Be(companyCtx.IdEmpresaCadastrada);
    }

    [Then(@"a primeira empresa da listagem deve ser a outra empresa cadastrada")]
    public void EntaoAPrimeiraEmpresaDaListagemDeveSerAOutraEmpresaCadastrada()
    {
        _empresas.Should().NotBeNull();
        _empresas!.Items.First().Id.Should().Be(companyCtx.IdOutraEmpresaCadastrada);
    }

    [Then(@"^o total da listagem de empresas deve ser (\d+)$")]
    public void EntaoOTotalDaListagemDeEmpresasDeveSer(int total)
    {
        _empresas.Should().NotBeNull();
        _empresas!.TotalCount.Should().Be(total);
    }

    [Then(@"os dados retornados devem ser da empresa cadastrada")]
    public void EntaoOsDadosRetornadosDevemSerDaEmpresaCadastrada()
    {
        _empresa.Should().NotBeNull();
        _empresa!.Id.Should().Be(companyCtx.IdEmpresaCadastrada);
        _empresa.Cnpj.Should().Be(companyCtx.CnpjEmpresaCadastrada);
    }
}
