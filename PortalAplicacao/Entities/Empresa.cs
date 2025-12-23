namespace PortalAplicacao.Entities
{
    public class Empresa : Usuario
    {

        public string Nome { get; set; }
        public string Cnpj { get; set; }

        

        public List <Cotacao> Cotacao { get; set; }       
    }
}
