using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace HostingPlatform.API.Swagger
{
    public class FormFileOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            // buscamos parámetros de tipo IFormFile o colecciones de IFormFile
            var fileParams = context.MethodInfo
                .GetParameters()
                .Where(p => p.ParameterType == typeof(IFormFile)
                         || p.ParameterType == typeof(IFormFileCollection));

            if (!fileParams.Any())
                return;

            // construimos el requestBody como multipart/form-data
            operation.RequestBody = new OpenApiRequestBody
            {
                Content =
                {
                    ["multipart/form-data"] = new OpenApiMediaType
                    {
                        Schema = new OpenApiSchema
                        {
                            Type       = "object",
                            Properties = fileParams
                                .ToDictionary(
                                    p => p.Name,
                                    p => new OpenApiSchema { Type = "string", Format = "binary" }
                                ),
                            Required = fileParams
                                .Where(p => !p.IsOptional())
                                .Select(p => p.Name)
                                .ToHashSet()
                        }
                    }
                }
            };
        }
    }

    static class ParameterInfoExtensions
    {
        public static bool IsOptional(this System.Reflection.ParameterInfo p) =>
            (p.HasDefaultValue || Nullable.GetUnderlyingType(p.ParameterType) != null);
    }
}
