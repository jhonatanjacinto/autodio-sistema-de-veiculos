using AutoDio.Core.Models;

namespace AutoDio.Api.Contracts.Veiculos.CreateVeiculo;

public record CreateVeiculoRequest
{
    public string Modelo { get; set; }
    public string Marca { get; set; }
    public decimal Preco { get; set; }
    public int Ano { get; set; }
    public string? Descricao { get; set; }
    public bool IsAtivo { get; set; } = true;
    public bool IsDisponivel { get; set; } = true;
    
    public static explicit operator Veiculo(CreateVeiculoRequest request) => new()
    {
        Modelo = request.Modelo,
        Marca = request.Marca,
        Preco = request.Preco,
        Ano = request.Ano,
        Descricao = request.Descricao,
        IsAtivo = request.IsAtivo,
        IsDisponivel = request.IsDisponivel
    };
}