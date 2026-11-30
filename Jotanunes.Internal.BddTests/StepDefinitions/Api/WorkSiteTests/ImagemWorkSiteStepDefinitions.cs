using System.Text.Json;

using AwesomeAssertions;

using Jotanunes.Internal.BddTests.Support.Contexts;
using Jotanunes.Internal.BddTests.Support.Fixtures;
using Jotanunes.Internal.BddTests.Support.Fixtures.ApiClients;

using Moq;

namespace Jotanunes.Internal.BddTests.StepDefinitions.Api.WorkSiteTests;

[Binding]
internal class ImagemWorkSiteStepDefinitions(
    WorkSiteApiClientFixture workSiteFix,
    ApiClientFixture apiClientFixture,
    ApiWebAppFactoryFixture apiWebAppFactory,
    WorkSiteGivenContext workSiteCtx,
    WorkSiteResultContext workSiteResultCtx,
    HttpResponseContext httpResponseCtx)
{
    private readonly Dictionary<string, byte[]> _armazenamento = [];
    private string? _enderecoAnterior;

    [BeforeScenario]
    public void SimularArmazenamento()
    {
        apiWebAppFactory.MockDocumentStorage
            .Setup(s => s.UploadAsync(It.IsAny<string>(), It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Returns(async (string chave, Stream conteudo, string _, CancellationToken token) =>
            {
                using var copia = new MemoryStream();
                await conteudo.CopyToAsync(copia, token);
                _armazenamento[chave] = copia.ToArray();
            });
        apiWebAppFactory.MockDocumentStorage
            .Setup(s => s.DownloadAsync(It.Is<string>(c => c.StartsWith("work-sites/")), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string chave, CancellationToken _) => new MemoryStream(_armazenamento[chave]));
    }

    [When(@"^eu cadastrar a obra ""(.*)"" com (?:uma imagem|um arquivo) (PNG|JPEG|PDF)(?: como imagem)?$")]
    public async Task QuandoEuCadastrarAObraComImagem(string nome, string formato)
    {
        workSiteResultCtx.Obra = await workSiteFix.CreateWithImageAsync(nome, Arquivo(formato));
    }

    [When(@"^eu cadastrar por formulário a obra ""(.*)"" sem imagem$")]
    public async Task QuandoEuCadastrarPorFormularioAObraSemImagem(string nome)
    {
        workSiteResultCtx.Obra = await workSiteFix.CreateWithImageAsync(nome, null);
    }

    [Given(@"^que eu enviei uma imagem (PNG|JPEG) para a obra cadastrada$")]
    [When(@"^eu enviar uma imagem (PNG|JPEG) para a obra cadastrada$")]
    public async Task QuandoEuEnviarUmaImagem(string formato)
    {
        _enderecoAnterior = workSiteResultCtx.Obra?.ImageUrl;
        workSiteResultCtx.Obra = await workSiteFix.SetImageAsync(workSiteCtx.IdObraCadastrada!.Value, Arquivo(formato));
    }

    [When(@"^eu enviar o formulário de imagem vazio para a obra cadastrada$")]
    public async Task QuandoEuEnviarOFormularioDeImagemVazio()
    {
        await workSiteFix.SetImageAsync(workSiteCtx.IdObraCadastrada!.Value, null);
    }

    [When(@"^eu remover a imagem da obra cadastrada$")]
    public async Task QuandoEuRemoverAImagem()
    {
        workSiteResultCtx.Obra = await workSiteFix.RemoveImageAsync(workSiteCtx.IdObraCadastrada!.Value);
    }

    [When(@"^eu consultar a imagem da obra cadastrada$")]
    public async Task QuandoEuConsultarAImagem()
    {
        httpResponseCtx.Response = await apiClientFixture.Client
            .GetAsync($"{WorkSiteApiClientFixture.BASE_URL}/{workSiteCtx.IdObraCadastrada}/image");
    }

    [When(@"^eu consultar a documentação da API$")]
    public async Task QuandoEuConsultarADocumentacaoDaApi()
    {
        httpResponseCtx.Response = await apiClientFixture.Client.GetAsync("/swagger/v1/swagger.json");
    }

    [Then(@"^a obra retornada deve ter imagem$")]
    public void EntaoAObraRetornadaDeveTerImagem()
    {
        workSiteResultCtx.Obra!.ImageUrl.Should().NotBeNullOrEmpty();
    }

    [Then(@"^a obra retornada não deve ter imagem$")]
    public void EntaoAObraRetornadaNaoDeveTerImagem()
    {
        workSiteResultCtx.Obra.Should().NotBeNull();
        workSiteResultCtx.Obra!.ImageUrl.Should().BeNull();
    }

    [Then(@"^o endereço da imagem deve ter mudado$")]
    public void EntaoOEnderecoDaImagemDeveTerMudado()
    {
        _enderecoAnterior.Should().NotBeNullOrEmpty();
        workSiteResultCtx.Obra!.ImageUrl.Should().NotBe(_enderecoAnterior);
    }

    [Then(@"^o endereço da imagem deve devolver um arquivo ""(.*)""$")]
    public async Task EntaoOEnderecoDaImagemDeveDevolverUmArquivo(string contentType)
    {
        var resposta = await apiClientFixture.Client.GetAsync(workSiteResultCtx.Obra!.ImageUrl);

        resposta.IsSuccessStatusCode.Should().BeTrue();
        resposta.Content.Headers.ContentType!.MediaType.Should().Be(contentType);
        (await resposta.Content.ReadAsByteArrayAsync()).Should().Equal(Arquivo(contentType == "image/png" ? "PNG" : "JPEG"));
    }

    [Then(@"^a listagem de obras deve trazer a mesma imagem$")]
    public async Task EntaoAListagemDeObrasDeveTrazerAMesmaImagem()
    {
        var obras = await workSiteFix.GetAsync();

        obras!.Single(o => o.Id == workSiteCtx.IdObraCadastrada).ImageUrl
            .Should().Be(workSiteResultCtx.Obra!.ImageUrl);
    }

    [Then(@"^o cadastro de obra deve aceitar ""(.*)"" e ""(.*)""$")]
    public async Task EntaoOCadastroDeObraDeveAceitar(string formatoJson, string formatoFormulario)
    {
        using var documentacao = JsonDocument.Parse(await httpResponseCtx.Response!.Content.ReadAsStringAsync());

        var formatos = documentacao.RootElement
            .GetProperty("paths").GetProperty(WorkSiteApiClientFixture.BASE_URL)
            .GetProperty("post").GetProperty("requestBody").GetProperty("content")
            .EnumerateObject().Select(f => f.Name);

        formatos.Should().BeEquivalentTo(formatoJson, formatoFormulario);
    }

    private static byte[] Arquivo(string formato)
    {
        return formato switch
        {
            "PNG" => [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x01],
            "JPEG" => [0xFF, 0xD8, 0xFF, 0xE0, 0x02],
            "PDF" => "%PDF-1.4 documento"u8.ToArray(),
            _ => throw new ArgumentException($"Formato '{formato}' não é reconhecido")
        };
    }
}
