using AutoDio.Api.Contracts;

namespace AutoDio.Api.Extensions;

public static class HttpResponseExtensions
{
    public static async Task WriteJsonErrorResponseAsync(this HttpResponse response, ErrorResponse error)
    {
        response.ContentType = "application/json";
        response.StatusCode = error.StatusCode;
        await response.WriteAsJsonAsync(error);
    }
}