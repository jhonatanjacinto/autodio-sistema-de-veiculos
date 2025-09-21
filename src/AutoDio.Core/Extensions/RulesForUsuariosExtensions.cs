using AutoDio.Core.Models;
using AutoDio.Core.Validations.ErrorMessages;
using FluentValidation;

namespace AutoDio.Core.Extensions;

public static class RulesForUsuariosExtensions
{
    public static IRuleBuilder<T, string> ValidateNomeUsuario<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .NotEmpty().WithMessage(UsuarioErrorMessages.NomeRequired)
            .MaximumLength(50).WithMessage(UsuarioErrorMessages.NomeMaxLength.Replace("{MaxLength}", "50"));
    }
    
    public static IRuleBuilder<T, string> ValidateSobrenomeUsuario<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .NotEmpty().WithMessage(UsuarioErrorMessages.SobrenomeRequired)
            .MaximumLength(100).WithMessage(UsuarioErrorMessages.SobrenomeMaxLength.Replace("{MaxLength}", "100"));
    }
    
    public static IRuleBuilder<T, string> ValidateEmailUsuario<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .NotEmpty().WithMessage(UsuarioErrorMessages.EmailRequired)
            .EmailAddress().WithMessage(UsuarioErrorMessages.EmailInvalid);
    }

    public static IRuleBuilder<T, string> ValidateSenhaUsuario<T>(this IRuleBuilder<T, string> ruleBuilder)
    {
        return ruleBuilder
            .NotEmpty().WithMessage(UsuarioErrorMessages.SenhaRequired)
            .MinimumLength(6).WithMessage(UsuarioErrorMessages.SenhaMinLength.Replace("{MinLength}", "6"))
            .MaximumLength(100).WithMessage(UsuarioErrorMessages.SenhaMaxLength.Replace("{MaxLength}", "100"));
    }
}