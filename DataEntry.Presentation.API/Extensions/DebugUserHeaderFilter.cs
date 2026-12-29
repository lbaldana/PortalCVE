#if DEBUG
using DataEntry.Presentation.Common;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace DataEntry.Presentation.API.Extensions;

// Mostra no Swagger o header de usuário de teste (só no build DEBUG)
public class DebugUserHeaderFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        operation.Parameters ??= new List<OpenApiParameter>();
        operation.Parameters.Add(new OpenApiParameter
        {
            Name = HttpCurrentUser.DebugEmailHeader,
            In = ParameterLocation.Header,
            Required = false,
            Description = "Somente DEBUG e sem token: e-mail do usuário de teste",
            Schema = new OpenApiSchema { Type = "string" }
        });
    }
}
#endif
