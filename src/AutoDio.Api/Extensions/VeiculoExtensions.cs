using AutoDio.Api.Contracts.Veiculos.GetAllVeiculos;
using AutoDio.Api.Contracts.Veiculos.GetVeiculoById;
using AutoDio.Api.Contracts.Veiculos.GetVeiculosAtivos;
using AutoDio.Core.Models;

namespace AutoDio.Api.Extensions;

public static class VeiculoExtensions
{
    public static VeiculoResponse ToVeiculoResponse(this Veiculo veiculo) =>
        new()
        {
            Id = veiculo.Id,
            Modelo = veiculo.Modelo,
            Marca = veiculo.Marca,
            Preco = veiculo.Preco,
            Foto = veiculo.Foto,
            Ano = veiculo.Ano,
            IsAtivo = veiculo.IsAtivo
        };
    
    public static VeiculoAtivoResponse ToVeiculoAtivoResponse(this Veiculo veiculo) =>
        new()
        {
            Id = veiculo.Id,
            Modelo = veiculo.Modelo,
            Marca = veiculo.Marca,
            Preco = veiculo.Preco,
            Ano = veiculo.Ano,
            Foto = veiculo.Foto
        };
    
    public static VeiculoByIdResponse ToVeiculoByIdResponse(this Veiculo veiculo) =>
        new()
        {
            Id = veiculo.Id,
            Modelo = veiculo.Modelo,
            Marca = veiculo.Marca,
            Preco = veiculo.Preco,
            Foto = veiculo.Foto,
            Ano = veiculo.Ano,
            Descricao = veiculo.Descricao,
            IsAtivo = veiculo.IsAtivo,
            IsDisponivel = veiculo.IsDisponivel
        };
}