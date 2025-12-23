using PortalAplicacao.Entities;

namespace PortalAplicacao.Dtos.Response
{
    public class EmpresaResponse
    {
        public string Nome { get; set; }
        public string Cnpj { get; set; }

        public string Email { get; set; }

        public Guid Id { get; set; }

    }
}
