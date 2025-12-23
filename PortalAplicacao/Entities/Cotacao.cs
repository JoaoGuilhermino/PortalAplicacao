namespace PortalAplicacao.Entities
{
    public class Cotacao
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Nome { get; set; } = string.Empty;

        public decimal? Orcamento { get; set; }
        public string Servico { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public Guid EmpresaId { get; set; }
        



        #region
        public Empresa? Empresa { get; set; }
       

        public List<Proposta>? Propostas { get; set; }
        #endregion
    }
}
