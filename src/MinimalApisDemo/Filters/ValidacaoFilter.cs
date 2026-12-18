using System.ComponentModel.DataAnnotations;

namespace MinimalApisDemo.Filters;

// Validação em um lugar só, em vez de repetida em cada handler.
public sealed class ValidacaoFilter<T> : IEndpointFilter where T : class
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var argumento = context.Arguments.OfType<T>().FirstOrDefault();
        if (argumento is null)
            return Results.BadRequest();

        var resultados = new List<ValidationResult>();
        var valido = Validator.TryValidateObject(
            argumento, new ValidationContext(argumento), resultados, validateAllProperties: true);

        if (!valido)
        {
            var erros = resultados
                .GroupBy(r => r.MemberNames.FirstOrDefault() ?? "")
                .ToDictionary(g => g.Key, g => g.Select(r => r.ErrorMessage ?? "Inválido").ToArray());

            return Results.ValidationProblem(erros);
        }

        return await next(context);
    }
}
