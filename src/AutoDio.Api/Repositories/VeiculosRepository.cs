using AutoDio.Api.DatabaseContext;
using AutoDio.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoDio.Api.Repositories;

public class VeiculosRepository(AutoDioDbContext dbContext)
{
    /// <summary>
    /// Recupera todos os veículos do banco de dados com paginação.
    /// </summary>
    /// <param name="page">Número da página (padrão: 1).</param>
    /// <param name="pageSize">Tamanho da página (padrão: 10).</param>
    /// <returns>Tupla contendo o total de veículos e a lista de veículos na página solicitada.</returns>
    public async Task<(int, List<Veiculo>)> GetAllVeiculosAsync(int page = 1, int pageSize = 10)
    {
        var totalVeiculos = await dbContext.Veiculos.CountAsync();
        var veiculos = await dbContext.Veiculos
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (totalVeiculos, veiculos);
    }
    
   /// <summary>
   /// Busca veículos ativos no banco de dados com paginação.
   /// </summary>
   /// <param name="page">Número da página \(padrão: 1\).</param>
   /// <param name="pageSize">Tamanho da página \(padrão: 10\).</param>
   /// <returns>Tupla contendo o total de veículos ativos e a lista de veículos ativos na página solicitada.</returns>
    public async Task<(int, List<Veiculo>)> GetVeiculosAtivosAsync(int page = 1, int pageSize = 10)
    {
        var totalVeiculosAtivos = await dbContext.Veiculos.CountAsync(v => v.IsAtivo);
        var veiculosAtivos = await dbContext.Veiculos.Where(v => v.IsAtivo)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (totalVeiculosAtivos, veiculosAtivos);
    }
    
    public async Task<Veiculo?> GetVeiculoByIdAsync(int id)
    {
        return await dbContext.Veiculos.FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<int> CreateVeiculoAsync(Veiculo veiculo)
    {
        dbContext.Veiculos.Add(veiculo);
        await dbContext.SaveChangesAsync();
        return veiculo.Id;
    }
    
    public async Task UpdateVeiculoAsync(Veiculo veiculo)
    {
        dbContext.Veiculos.Update(veiculo);
        await dbContext.SaveChangesAsync();
    }
    
    public async Task DeleteVeiculoAsync(Veiculo veiculo)
    {
        dbContext.Veiculos.Remove(veiculo);
        await dbContext.SaveChangesAsync();
    }
}