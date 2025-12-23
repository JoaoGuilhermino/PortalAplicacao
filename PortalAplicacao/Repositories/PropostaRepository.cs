using PortalAplicacao.Contexts;
using PortalAplicacao.Entities;

namespace PortalAplicacao.Repositories
{
    public class PropostaRepository
    {

        public void AddProposta(Proposta proposta)
        {
            using (var dataContext = new DataContext())
            {
                dataContext.Set<Proposta>().Add(proposta);
                dataContext.SaveChanges();
            }
        }

        public void UpdateProposta(Proposta proposta)
        {
            using (var dataContext = new DataContext())
            {
                dataContext.Set<Proposta>().Update(proposta);
                dataContext.SaveChanges();
            }
        }

        public void DeleteProposta(Proposta proposta)
        {
            using (var dataContext = new DataContext())
            {
                dataContext.Remove(proposta);
                dataContext.SaveChanges();
            }
        }

        public Proposta GetPropostaById(Guid id)
        {
            using (var dataContext = new DataContext())
            {
                return dataContext.Set<Proposta>().Find(id);
            }
        }

        public List<Proposta> GetAllPropostas()
        {
            using (var dataContext = new DataContext())
            {
                return dataContext.Set<Proposta>().ToList();
            }
        }

        public List<Proposta> GetPropostasByCotacaoId(Guid cotacaoId)
        {
            using (var dataContext = new DataContext())
            {
                return dataContext.Set<Proposta>()
                    .Where(p => p.CotacaoId == cotacaoId)
                    .ToList();
            }
        }
    }
}
