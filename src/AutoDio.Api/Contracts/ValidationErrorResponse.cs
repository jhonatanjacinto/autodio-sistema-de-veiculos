namespace AutoDio.Api.Contracts;

public record ValidationErrorResponse
{
    public int StatusCode { get; init; }
    public string Message { get; init; } = string.Empty;
    public IList<string> Errors { get; init; } = [];
}