namespace AutoDio.Core.Validations.ErrorMessages;

public static class UsuarioErrorMessages
{
    public const string NomeRequired = "O nome do usuário é obrigatório.";
    public const string NomeMaxLength = "O nome do usuário deve ter no máximo {MaxLength} caracteres.";
    public const string SobrenomeRequired = "O sobrenome do usuário é obrigatório.";
    public const string SobrenomeMaxLength = "O sobrenome do usuário deve ter no máximo {MaxLength} caracteres.";
    public const string EmailRequired = "O email do usuário é obrigatório.";
    public const string EmailInvalid = "O email do usuário deve ser um endereço de email válido.";
    public const string SenhaRequired = "A senha do usuário é obrigatória.";
    public const string SenhaMinLength = "A senha do usuário deve ter no mínimo {MinLength} caracteres.";
    public const string SenhaMaxLength = "A senha do usuário deve ter no máximo {MaxLength} caracteres.";
}