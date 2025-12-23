using PortalAplicacao.Entities;

namespace PortalAplicacao.Dtos.Response
{
    public class PropostaResponse
    {
        public Guid Id { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public bool? Deferido { get; set; }
        public Guid CotacaoId { get; set; }
        public Guid FornecedorId { get; set; }
        
    }
}
