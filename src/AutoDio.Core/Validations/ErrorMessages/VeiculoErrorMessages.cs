namespace AutoDio.Core.Validations.ErrorMessages;

public static class VeiculoErrorMessages
{
    public const string ModeloRequired = "O modelo do veículo é obrigatório.";
    public const string ModeloMaxLength = "O modelo do veículo não pode exceder {MaxLength} caracteres.";
    public const string MarcaRequired = "A marca do veículo é obrigatória.";
    public const string MarcaMaxLength = "A marca do veículo não pode exceder {MaxLength} caracteres.";
    public const string PrecoGreaterThanZero = "O preço do veículo deve ser maior que zero.";
    public const string AnoGreaterThan = "O ano do veículo deve ser maior que {Ano}.";
    public const string AnoLessThanOrEqualTo = "O ano do veículo não pode ser maior que o próximo ano.";
    public const string FotoInvalidExtension = "A foto do veículo deve ser um arquivo de imagem válido (jpg, jpeg, png, gif).";
    public const string FotoMaxLength = "O caminho da foto do veículo não pode exceder {MaxLength} caracteres.";
    public const string DescricaoMaxLength = "A descrição do veículo não pode exceder {MaxLength} caracteres.";
}