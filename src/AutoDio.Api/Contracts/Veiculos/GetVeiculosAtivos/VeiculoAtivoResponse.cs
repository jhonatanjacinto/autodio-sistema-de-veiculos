namespace AutoDio.Api.Contracts.Veiculos.GetVeiculosAtivos;

public record VeiculoAtivoResponse
{
    public int Id { get; init; }
    public string Modelo { get; init; } = string.Empty;
    public string Marca { get; init; } = string.Empty;
    public string? Foto { get; init; }
    public decimal Preco { get; init; }
    public int Ano { get; init; }
}