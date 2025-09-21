using AutoDio.Core.Extensions;
using AutoDio.Core.Models;
using FluentValidation;
using static System.IO.Path;

namespace AutoDio.Core.Validations;

public class VeiculoValidator : AbstractValidator<Veiculo>
{
    public VeiculoValidator()
    {
        RuleFor(v => v.Modelo).ValidateModeloVeiculo();
        RuleFor(v => v.Marca).ValidateMarcaVeiculo();
        RuleFor(v => v.Preco).ValidatePrecoVeiculo();
        RuleFor(v => v.Ano).ValidateAnoVeiculo();
        RuleFor(v => v.Foto).ValidateFotoVeiculo();
        RuleFor(v => v.Descricao).ValidateDescricaoVeiculo();
    }
}