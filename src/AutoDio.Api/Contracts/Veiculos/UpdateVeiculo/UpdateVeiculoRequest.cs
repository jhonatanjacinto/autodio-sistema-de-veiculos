using AutoDio.Core.Models;

namespace AutoDio.Api.Contracts.Veiculos.UpdateVeiculo;

public record UpdateVeiculoRequest
{
    public string Modelo { get; init; } = string.Empty;
    public string Marca { get; init; } = string.Empty;
    public decimal Preco { get; init; }
    public int Ano { get; init; }
    public string? Foto { get; init; }
    public string? Descricao { get; init; }
    public bool IsAtivo { get; init; } = true;
    public bool IsDisponivel { get; init; } = true;
    
    public static explicit operator Veiculo(UpdateVeiculoRequest request) => new()
    {
        Modelo = request.Modelo,
        Marca = request.Marca,
        Preco = request.Preco,
        Ano = request.Ano,
        Foto = request.Foto,
        Descricao = request.Descricao,
        IsAtivo = request.IsAtivo,
        IsDisponivel = request.IsDisponivel
    };
}