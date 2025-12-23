using PortalAplicacao.Contexts;
using PortalAplicacao.Dtos.Request;
using PortalAplicacao.Entities;

namespace PortalAplicacao.Repositories
{
    public class FornecedorRepository
    {
        public void AddFornecedor(Fornecedor fornecedor)
        {
            using (var dataContext = new DataContext())
            {
                dataContext.Set<Fornecedor>().Add(fornecedor);
                dataContext.SaveChanges();
            }
        }
        public void UpdateFornecedor(Fornecedor fornecedor)
        {
            using (var dataContext = new DataContext())
            {
                dataContext.Set<Fornecedor>().Update(fornecedor);
                dataContext.SaveChanges();
            }
        }

        public void DeleteFornecedor(Fornecedor fornecedor)
        {
            using (var dataContext = new DataContext())
            {
                dataContext.Remove(fornecedor);
                dataContext.SaveChanges();
            }
        }

        public Fornecedor GetFornecedorById(Guid id)
        {
            using (var dataContext = new DataContext())
            {
                return dataContext.Set<Fornecedor>().Find(id);
            }
        }

        public List<Fornecedor> GetAllFornecedores()
        {
            using (var dataContext = new DataContext())
            {
                return dataContext.Set<Fornecedor>().ToList();
            }
        }

        public Fornecedor Autenticar(AutenticarDto request)
        {
            using (var dataContext = new DataContext())
            {
                var forncedor = dataContext.Set<Fornecedor>()
                .FirstOrDefault(e =>
                    e.Email == request.Email &&
                    e.Senha == request.Senha
                );

                if (forncedor is null)
                    throw new ApplicationException("Usuario e senha não coincidem.");

                return forncedor;
            }
        }
    }
}
