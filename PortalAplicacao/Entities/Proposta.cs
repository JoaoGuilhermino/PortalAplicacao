namespace PortalAplicacao.Entities
{
    public class Proposta
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Descricao { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public bool? Deferido { get; set; }
        public Guid CotacaoId { get; set; }
        public Cotacao? Cotacao { get; set; }
        public Guid FornecedorId { get; set; }
        public Fornecedor? Fornecedor { get; set; }


    }
}
