using AutoDio.Api.Contracts.Veiculos.UpdateVeiculo;
using AutoDio.Core.Extensions;
using FluentValidation;

namespace AutoDio.Api.Validations.Veiculos;

public class UpdateVeiculoRequestValidator : AbstractValidator<UpdateVeiculoRequest>
{
    public UpdateVeiculoRequestValidator()
    {
        RuleFor(uvr => uvr.Modelo).ValidateModeloVeiculo();
        RuleFor(uvr => uvr.Marca).ValidateMarcaVeiculo();
        RuleFor(uvr => uvr.Preco).ValidatePrecoVeiculo();
        RuleFor(uvr => uvr.Ano).ValidateAnoVeiculo();
        RuleFor(uvr => uvr.Foto).ValidateFotoVeiculo();
        RuleFor(uvr => uvr.Descricao).ValidateDescricaoVeiculo();
    }
}