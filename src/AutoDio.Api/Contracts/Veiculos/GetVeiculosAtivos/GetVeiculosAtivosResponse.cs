namespace AutoDio.Api.Contracts.Veiculos.GetVeiculosAtivos;

public record GetVeiculosAtivosResponse
{
    public int CurrentPage { get; init; } = 1;
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public int TotalPages { get; init; }
    public List<VeiculoAtivoResponse> Veiculos { get; init; } = [];
}