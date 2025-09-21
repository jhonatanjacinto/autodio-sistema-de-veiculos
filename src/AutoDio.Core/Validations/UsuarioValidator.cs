using AutoDio.Core.Extensions;
using AutoDio.Core.Models;
using FluentValidation;

namespace AutoDio.Core.Validations;

public class UsuarioValidator : AbstractValidator<Usuario>
{
    public UsuarioValidator()
    {
        RuleFor(x => x.Nome).ValidateNomeUsuario();
        RuleFor(x => x.Sobrenome).ValidateSobrenomeUsuario();
        RuleFor(x => x.Email).ValidateEmailUsuario();
        RuleFor(x => x.Senha).ValidateSenhaUsuario();
    }
}