namespace ControleGastos.Api.Models
{
    public class Transacao
    {
        public enum TipoTransacao
        {
            Despesa,
            Receita
        }
        public int Id { get; set; }
        public string Descricao  { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public TipoTransacao Tipo { get; set; }
        public int PessoaId { get; set; }
        public Pessoa Pessoa { get; set; } = null!;
        public int CategoriaId { get; set; }
        public Categoria Categoria { get; set; } = null!;
    }
}
