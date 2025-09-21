namespace AutoDio.Api.Contracts.Veiculos.GetVeiculoById;

public record VeiculoByIdResponse
{
    public int Id { get; init; }
    public string Marca { get; init; } = string.Empty;
    public string Modelo { get; init; } = string.Empty;
    public decimal Preco { get; init; }
    public string? Foto { get; init; }
    public int Ano { get; init; }
    public string? Descricao { get; init; }
    public bool IsDisponivel { get; init; }
    public bool IsAtivo { get; init; }
}