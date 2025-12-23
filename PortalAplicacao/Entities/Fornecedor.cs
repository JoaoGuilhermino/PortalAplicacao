namespace PortalAplicacao.Entities
{
    public class Fornecedor : Usuario
    {
        public string Nome { get; set; } = string.Empty;
        public string Cnpj { get; set; } = string.Empty;
        public string Nicho { get; set; } = string.Empty;
        public List<Proposta>? Propostas { get; set; }

    }
}
