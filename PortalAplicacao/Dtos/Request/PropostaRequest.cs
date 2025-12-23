namespace PortalAplicacao.Dtos.Request
{
    public class PropostaRequest
    {
        public string Descricao { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public Guid CotacaoId { get; set; }
        public Guid FornecedorId { get; set; }
    }
}
