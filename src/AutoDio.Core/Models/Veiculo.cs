namespace AutoDio.Core.Models;

public class Veiculo
{
    public int Id { get; set; }
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public decimal Preco { get; set; }
    public string? Foto { get; set; }
    public int Ano { get; set; }
    public string? Descricao { get; set; }
    public bool IsDisponivel { get; set; } = false;
    public bool IsAtivo { get; set; } = false;
}