using AutoDio.Core.Validations.ErrorMessages;
using FluentValidation;
using static System.IO.Path;

namespace AutoDio.Core.Extensions;

public static class RulesForVeiculosExtensions
{
    public static IRuleBuilder<T, string> ValidateModeloVeiculo<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder.NotEmpty()
            .WithMessage(VeiculoErrorMessages.ModeloRequired)
            .MaximumLength(100)
            .WithMessage(VeiculoErrorMessages.ModeloMaxLength.Replace("{MaxLength}", "100"));
    }

    public static IRuleBuilder<T, string> ValidateMarcaVeiculo<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder.NotEmpty()
            .WithMessage(VeiculoErrorMessages.MarcaRequired)
            .MaximumLength(100)
            .WithMessage(VeiculoErrorMessages.MarcaMaxLength.Replace("{MaxLength}", "100"));
    }

    public static IRuleBuilder<T, decimal> ValidatePrecoVeiculo<T>(this IRuleBuilder<T, decimal> ruleBuilder)
    {
        return ruleBuilder.GreaterThan(0)
            .WithMessage(VeiculoErrorMessages.PrecoGreaterThanZero);
    }
    
    public static IRuleBuilder<T, int> ValidateAnoVeiculo<T>(this IRuleBuilder<T, int> ruleBuilder)
    {
        return ruleBuilder.GreaterThan(1900)
            .WithMessage(VeiculoErrorMessages.AnoGreaterThan.Replace("{Ano}", "1900"))
            .LessThanOrEqualTo(DateTime.Now.Year + 1)
            .WithMessage(VeiculoErrorMessages.AnoLessThanOrEqualTo);
    }
    
    public static IRuleBuilder<T, string?> ValidateFotoVeiculo<T>(this IRuleBuilder<T, string?> ruleBuilder)
    {
        return ruleBuilder.Custom((foto, context) =>
            {
                if (string.IsNullOrEmpty(foto)) 
                    return;
                
                string[] validExtensions = [".jpg", ".jpeg", ".png", ".gif"];
                var extension = GetExtension(foto).ToLower();
                if (!validExtensions.Contains(extension))
                    context.AddFailure(VeiculoErrorMessages.FotoInvalidExtension);
                
            })
            .MaximumLength(200)
            .WithMessage(VeiculoErrorMessages.FotoMaxLength.Replace("{MaxLength}", "200"));
    }
    
    public static IRuleBuilder<T, string?> ValidateDescricaoVeiculo<T>(this IRuleBuilder<T, string?> ruleBuilder)
    {
        return ruleBuilder.MaximumLength(2000)
            .WithMessage(VeiculoErrorMessages.DescricaoMaxLength.Replace("{MaxLength}", "2000"));
    }
}