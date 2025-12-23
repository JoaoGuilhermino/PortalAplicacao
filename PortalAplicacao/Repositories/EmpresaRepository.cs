using PortalAplicacao.Contexts;
using PortalAplicacao.Dtos.Request;
using PortalAplicacao.Entities;

namespace PortalAplicacao.Repositories
{
    public class EmpresaRepository
    {
        public void AddEmpresa(Empresa empresa)
        {
            using (var dataContext = new DataContext())
            {
                dataContext.Set<Empresa>().Add(empresa);
                dataContext.SaveChanges();
            }
        }
        public void UpdateEmpresa(Empresa empresa)
        {
            using (var dataContext = new DataContext())
            {
                dataContext.Set<Empresa>().Update(empresa);
                dataContext.SaveChanges();
            }
        }
        public void DeleteEmpresa(Empresa empresa)
        {
            using (var dataContext = new DataContext())
            {
                dataContext.Remove(empresa);
                dataContext.SaveChanges();
            }
        }
        public Empresa GetEmpresaById(Guid id)
        {
            using (var dataContext = new DataContext())
            {
                return dataContext.Set<Empresa>().Find(id);
            }
        }
        public List<Empresa> GetAllEmpresas()
        {
            using (var dataContext = new DataContext())
            {
                return dataContext.Set<Empresa>().ToList();
            }
        }

        public Empresa Autenticar(AutenticarDto request)
        {
            using (var dataContext = new DataContext())
            {
                var empresa = dataContext.Set<Empresa>()
                .FirstOrDefault(e =>
                    e.Email == request.Email &&
                    e.Senha == request.Senha
                );

                if (empresa is null)
                    throw new ApplicationException("Usuario e senha não coincidem.");

                return empresa;
            }
        }
    }
}
