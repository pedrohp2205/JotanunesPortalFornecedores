using Jotanunes.Internal.BddTests.Drivers;
using Jotanunes.Internal.BddTests.Support.Contexts;
using Jotanunes.Internal.BddTests.Support.Fixtures;

namespace Jotanunes.Internal.BddTests.StepDefinitions.Shared;

[Binding]
internal class WorkSiteStepDefinitions(
    DatabaseFixture databaseFixture,
    WorkSiteGivenContext workSiteCtx)
{
    [Given(@"^que existe uma obra cadastrada$")]
    public async Task DadoQueExisteUmaObraCadastrada()
    {
        await using var context = databaseFixture.CreateDbContext();

        var obra = WorkSiteDomainDriver.CriarObraValida();
        context.WorkSites.Add(obra);
        await context.SaveChangesAsync();

        workSiteCtx.IdObraCadastrada = obra.Id;
    }

    [Given(@"^que existe outra obra cadastrada$")]
    public async Task DadoQueExisteOutraObraCadastrada()
    {
        await using var context = databaseFixture.CreateDbContext();

        var obra = WorkSiteDomainDriver.CriarObraValida("Outra Obra");
        context.WorkSites.Add(obra);
        await context.SaveChangesAsync();

        workSiteCtx.IdOutraObraCadastrada = obra.Id;
    }

    [Given(@"^que a outra obra foi excluída$")]
    public async Task DadoQueAOutraObraFoiExcluida()
    {
        await using var context = databaseFixture.CreateDbContext();

        var obra = await context.WorkSites.FindAsync(workSiteCtx.IdOutraObraCadastrada!.Value);
        context.WorkSites.Remove(obra!);
        await context.SaveChangesAsync();
    }
}
