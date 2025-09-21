using AutoDio.Api.Contracts;
using FluentValidation;

namespace AutoDio.Api.Filters;

public class ValidationFilter<T, TV> : IEndpointFilter where T : class where TV : AbstractValidator<T>
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var arg = context.Arguments.OfType<T>().FirstOrDefault();
        if (arg is null)
        {
            return Results.BadRequest(
                new ErrorResponse
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = "Argumento de entrada nulo ou inválido."
                }
            );
        }
        
        var validator = Activator.CreateInstance<TV>();
        var validationResult = await validator.ValidateAsync(arg);
        
        if (validationResult.IsValid) 
            return await next(context);
        
        var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
        return Results.BadRequest(
            new ValidationErrorResponse
            {
                StatusCode = StatusCodes.Status400BadRequest,
                Message = "Erro(s) de validação encontrados.",
                Errors = errors
            }
        );
    }
}