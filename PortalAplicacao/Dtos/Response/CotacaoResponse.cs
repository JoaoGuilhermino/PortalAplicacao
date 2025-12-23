namespace PortalAplicacao.Dtos.Response
{
    public class CotacaoResponse
    {
        public Guid Id { get; set; } 
        public string Nome { get; set; } 
        public decimal? Orcamento { get; set; }
        public string Servico { get; set; } 
        public string Descricao { get; set; } 
        public Guid EmpresaId { get; set; }
    }
}
