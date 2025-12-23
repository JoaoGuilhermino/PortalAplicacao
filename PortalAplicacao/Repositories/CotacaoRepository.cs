using PortalAplicacao.Contexts;
using PortalAplicacao.Entities;

namespace PortalAplicacao.Repositories
{
    public class CotacaoRepository
    {
        public void AddCotacao(Cotacao cotacao)
        {
            using (var dataContext = new DataContext())
            {
                dataContext.Set<Cotacao>().Add(cotacao);
                dataContext.SaveChanges();
            }
        }
        public void UpdateCotacao(Cotacao cotacao)
        {
            using (var dataContext = new DataContext())
            {
                dataContext.Set<Cotacao>().Update(cotacao);
                dataContext.SaveChanges();
            }
        }

        public void DeleteCotacao(Cotacao cotacao)
        {
            using (var dataContext = new DataContext())
            {
                dataContext.Remove(cotacao);
                dataContext.SaveChanges();
            }
        }

        public Cotacao GetCotacaoById(Guid id)
        {
            using (var dataContext = new DataContext())
            {
                return dataContext.Set<Cotacao>().Find(id);
            }
        }
        public List<Cotacao> GetAllCotacoes()
        {
            using (var dataContext = new DataContext())
            {
                return dataContext.Set<Cotacao>().ToList();
            }
        }

        public List<Cotacao> GetCotacaoByIdEmpresa(Guid idEmpresa)
        {
            using (var dataContext = new DataContext())
            {
                return dataContext.Set<Cotacao>()
                    .Where(c=> c.EmpresaId == idEmpresa)
                    .ToList();
            }
        }


    }
}
