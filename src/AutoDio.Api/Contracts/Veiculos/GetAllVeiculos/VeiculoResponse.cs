namespace AutoDio.Api.Contracts.Veiculos.GetAllVeiculos;

public record VeiculoResponse
{
    public int Id { get; init; }
    public string Modelo { get; init; } = string.Empty;
    public string Marca { get; init; } = string.Empty;
    public string? Foto { get; init; }
    public decimal Preco { get; init; }
    public int Ano { get; init; }
    public bool IsAtivo { get; init; }
}