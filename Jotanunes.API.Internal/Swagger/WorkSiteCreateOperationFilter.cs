using Jotanunes.API.Internal.Controllers;
using Jotanunes.API.Internal.Models;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Jotanunes.API.Internal.Swagger;

// O OpenAPI só aceita uma operação por rota e método. O cadastro de obra tem duas (JSON e multipart),
// então a documentação parte da JSON e recebe aqui o formulário com imagem.
public class WorkSiteCreateOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (context.MethodInfo.DeclaringType != typeof(WorkSiteController)
            || context.MethodInfo.Name != nameof(WorkSiteController.Create))
        {
            return;
        }

        operation.RequestBody.Content["multipart/form-data"] = new OpenApiMediaType
        {
            Schema = context.SchemaGenerator.GenerateSchema(typeof(WorkSiteCreateForm), context.SchemaRepository)
        };
    }
}
