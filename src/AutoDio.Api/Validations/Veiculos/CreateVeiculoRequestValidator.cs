using AutoDio.Api.Contracts.Veiculos.CreateVeiculo;
using AutoDio.Core.Extensions;
using FluentValidation;

namespace AutoDio.Api.Validations.Veiculos;

public class CreateVeiculoRequestValidator : AbstractValidator<CreateVeiculoRequest>
{
    public CreateVeiculoRequestValidator()
    {
        RuleFor(cvr => cvr.Modelo).ValidateModeloVeiculo();
        RuleFor(cvr => cvr.Marca).ValidateMarcaVeiculo();
        RuleFor(cvr => cvr.Preco).ValidatePrecoVeiculo();
        RuleFor(cvr => cvr.Ano).ValidateAnoVeiculo();
        RuleFor(cvr => cvr.Descricao).ValidateDescricaoVeiculo();
    }
}