namespace PortalAplicacao.Dtos.Request
{
    public class CotacaoRequest
    {
        public string? Nome { get; set; }
        public decimal Orcamento { get; set; }
        public string? Servico { get; set; }
        public string? Descricao { get; set; }
        public Guid EmpresaId { get; set; }


    }
}
