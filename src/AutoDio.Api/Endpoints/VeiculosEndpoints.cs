using AutoDio.Api.Contracts;
using AutoDio.Api.Contracts.Veiculos.CreateVeiculo;
using AutoDio.Api.Contracts.Veiculos.GetAllVeiculos;
using AutoDio.Api.Contracts.Veiculos.GetVeiculoById;
using AutoDio.Api.Contracts.Veiculos.GetVeiculosAtivos;
using AutoDio.Api.Contracts.Veiculos.UpdateVeiculo;
using AutoDio.Api.Extensions;
using AutoDio.Api.Repositories;
using AutoDio.Api.Validations.Veiculos;
using AutoDio.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace AutoDio.Api.Endpoints;

public static class VeiculosEndpoints
{
    public static IEndpointRouteBuilder MapVeiculosEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/veiculos").WithName("Veículos");
        
        group.MapGet("/", GetAllVeiculosAsync)
            .WithName("GetAllVeiculos")
            .WithSummary("Obtém a lista paginada completa de veículos (ativos e inativos).")
            .RequireAuthorization()
            .Produces<GetAllVeiculosResponse>()
            .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);
        
        group.MapGet("/{id:int}", GetVeiculoByIdAsync)
            .WithName("GetVeiculoById")
            .WithSummary("Obtém os detalhes de um veículo específico pelo seu ID.")
            .RequireAuthorization()
            .Produces<VeiculoByIdResponse>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);
        
        group.MapPost("/", CreateVeiculoAsync)
            .WithName("CreateVeiculo")
            .WithSummary("Cadastra um novo veículo.")
            .WithValidation<CreateVeiculoRequest, CreateVeiculoRequestValidator>()
            .RequireAuthorization()
            .Produces(StatusCodes.Status201Created)
            .Produces<ValidationErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);
        
        group.MapPut("/{id:int}", UpdateVeiculoAsync)
            .WithName("UpdateVeiculo")
            .WithSummary("Atualiza os dados de um veículo existente.")
            .WithValidation<UpdateVeiculoRequest, UpdateVeiculoRequestValidator>()
            .RequireAuthorization()
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ValidationErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);
        
        group.MapDelete("/{id:int}", DeleteVeiculoAsync)
            .WithName("DeleteVeiculo")
            .WithSummary("Remove um veículo do sistema.")
            .RequireAuthorization()
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound)
            .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);
        
        group.MapGet("/ativos", GetVeiculosAtivosAsync)
            .WithName("GetVeiculosAtivos")
            .WithSummary("Obtém a lista paginada de veículos ativos.")
            .Produces<GetVeiculosAtivosResponse>()
            .Produces<ErrorResponse>(StatusCodes.Status500InternalServerError);

        return endpoints;
    }

    /**
     * Retorna a lista paginada de todos os veículos (ativos e inativos) cadastrados no sistema.
     */
    private static async Task<IResult> GetAllVeiculosAsync(
        VeiculosRepository veiculosRepository,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10
    )
    {
        if (page < 1)
            page = 1;
        
        if (pageSize is <= 0 or > 100)
            pageSize = 10;

        var (totalVeiculos, veiculos) = await veiculosRepository.GetAllVeiculosAsync(page, pageSize);
        var response = new GetAllVeiculosResponse
        {
            CurrentPage = page,
            PageSize = pageSize,
            TotalCount = totalVeiculos,
            TotalPages = (int)Math.Ceiling(totalVeiculos / (double)pageSize),
            Veiculos = veiculos.Select(v => v.ToVeiculoResponse()).ToList()
        };
        
        return Results.Ok(response);
    }
    
    /**
     * Retorna a lista paginada de veículos ativos cadastrados no sistema para visualização pública.
     */
    private static async Task<IResult> GetVeiculosAtivosAsync(
        VeiculosRepository veiculosRepository,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10
    )
    {
        if (page < 1)
            page = 1;
        
        if (pageSize is <= 0 or > 100)
            pageSize = 10;
        
        var (totalVeiculosAtivos, veiculosAtivos) = await veiculosRepository.GetVeiculosAtivosAsync(page, pageSize);
        var response = new GetVeiculosAtivosResponse
        {
            CurrentPage = page,
            PageSize = pageSize,
            TotalCount = totalVeiculosAtivos,
            TotalPages = (int)Math.Ceiling(totalVeiculosAtivos / (double)pageSize),
            Veiculos = veiculosAtivos.Select(v => v.ToVeiculoAtivoResponse()).ToList()
        };
        
        return Results.Ok(response);
    }
    
    /**
     * Retorna os detalhes de um veículo específico pelo seu ID.
     */
    private static async Task<IResult> GetVeiculoByIdAsync(
        int id,
        VeiculosRepository veiculosRepository
    )
    {
        if (id < 1)
            return Results.BadRequest(new ErrorResponse
            {
                StatusCode = StatusCodes.Status400BadRequest,
                Message = "ID do veículo inválido."
            });

        var veiculo = await veiculosRepository.GetVeiculoByIdAsync(id);
        if (veiculo is null)
            return Results.NotFound(new ErrorResponse
            {
                StatusCode = StatusCodes.Status404NotFound,
                Message = "Veículo não encontrado."
            });

        var response = veiculo.ToVeiculoByIdResponse();
        return Results.Ok(response);
    }
    
    /**
     * Cadastra um novo veículo no sistema.
     */
    private static async Task<IResult> CreateVeiculoAsync(
        [FromBody] CreateVeiculoRequest request,
        VeiculosRepository veiculosRepository
    )
    {
        var veiculo = (Veiculo)request;
        var veiculoId = await veiculosRepository.CreateVeiculoAsync(veiculo);
        return Results.Created($"/veiculos/{veiculoId}", veiculo.ToVeiculoByIdResponse());
    }

    /**
     * Atualiza os dados de um veículo existente.
     */
    private static async Task<IResult> UpdateVeiculoAsync(
        int id,
        [FromBody] UpdateVeiculoRequest request,
        VeiculosRepository veiculosRepository
    )
    {
        if (id < 1)
            return Results.BadRequest(new ErrorResponse
            {
                StatusCode = StatusCodes.Status400BadRequest,
                Message = "ID do veículo inválido."
            });

        var veiculo = await veiculosRepository.GetVeiculoByIdAsync(id);
        if (veiculo is null)
            return Results.NotFound(new ErrorResponse
            {
                StatusCode = StatusCodes.Status404NotFound,
                Message = "Veículo não encontrado."
            });
        
        return Results.NoContent();
    }
    
    /**
     * Remove um veículo do sistema.
     */
    private static async Task<IResult> DeleteVeiculoAsync(
        int id,
        VeiculosRepository veiculosRepository
    )
    {
        if (id < 1)
            return Results.BadRequest(new ErrorResponse
            {
                StatusCode = StatusCodes.Status400BadRequest,
                Message = "ID do veículo inválido."
            });
        
        var veiculo = await veiculosRepository.GetVeiculoByIdAsync(id);
        if (veiculo is null)
            return Results.NotFound(new ErrorResponse
            {
                StatusCode = StatusCodes.Status404NotFound,
                Message = "Veículo não encontrado."
            });
        
        await veiculosRepository.DeleteVeiculoAsync(veiculo);
        
        // TODO: Remover a foto associada ao veículo, se aplicável.
        
        return Results.NoContent();
    }
}