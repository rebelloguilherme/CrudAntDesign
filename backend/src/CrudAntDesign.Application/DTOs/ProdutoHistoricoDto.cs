namespace CrudAntDesign.Application.DTOs;

public class ProdutoHistoricoDto
{
    public int Id { get; set; }
    public int ProdutoId { get; set; }
    public string Acao { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public DateTime DataHora { get; set; }
}
