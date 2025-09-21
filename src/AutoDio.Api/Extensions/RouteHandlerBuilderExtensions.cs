using AutoDio.Api.Filters;
using FluentValidation;

namespace AutoDio.Api.Extensions;

public static class RouteHandlerBuilderExtensions
{
    public static RouteHandlerBuilder WithValidation<T, TV>(this RouteHandlerBuilder builder) where T : class where TV : AbstractValidator<T>
    {
        return builder.AddEndpointFilter<ValidationFilter<T, TV>>();
    }
}