using System.Data.Common;
using AutoDio.Api.Contracts;
using AutoDio.Api.Extensions;
using Microsoft.EntityFrameworkCore;

namespace AutoDio.Api.Middlewares;

public class GlobalExceptionHandlerMiddleware(ILogger<GlobalExceptionHandlerMiddleware> logger) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (BadHttpRequestException e)
        {
            logger.LogError(e, e.Message);
            var message = e.Message switch 
            {
               var m when m.Contains("body too large") => "Requisição inválida. O corpo da requisição é muito grande.",
               var m when m.Contains("JSON") => "Requisição inválida. Verifique o formato do JSON enviado.",
               var m when m.Contains("Malformed") => "Requisição inválida. O corpo da requisição está malformado.",
               var m when m.Contains("Invalid content type") => "Requisição inválida. O tipo de conteúdo não é suportado.",
                _ => "Requisição inválida."
            };
            
            await context.Response.WriteJsonErrorResponseAsync(
                new ErrorResponse 
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = message
                }
            );
        }
        catch (Exception e)
        {
            logger.LogError(e, e.Message);
            var message = e switch
            {
                DbException dbEx when dbEx.Message.Contains("The server was not found or was not accessible") 
                    => "Erro ao conectar ao banco de dados. Verifique a conexão com o banco de dados.",
                DbUpdateException { InnerException: DbException dbEx } when dbEx.Message.Contains("duplicate key") 
                    => "Conflito ao processar a requisição. Verifique se os dados enviados já existem no sistema.",
                DbUpdateException { InnerException: DbException dbEx } when dbEx.Message.Contains("conflicted with the reference constraint") 
                    => "Conflito ao processar a requisição. Verifique se os dados enviados estão corretos.",
                _ => "Ocorreu um erro interno no servidor. Tente novamente mais tarde."
            };
            
            await context.Response.WriteJsonErrorResponseAsync(
                new ErrorResponse
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = message
                }
            );
        }
    }
}