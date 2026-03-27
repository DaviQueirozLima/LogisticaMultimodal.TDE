using LogisticaMultimodal.TDE.Domain.Entities;
using LogisticaMultimodal.TDE.Domain.Interfaces;

namespace LogisticaMultimodal.TDE.Infrastructure.Repositories
{
    public class MemoryFreteRepository : IFreteRepository
    {
        private readonly List<Frete> _fretes = new List<Frete>();

        public void Salvar(Frete frete)
        {
            _fretes.Add(frete);
            Console.WriteLine($"[DB] Frete {frete.Id} registrado com sucesso.");
        }

        public IEnumerable<Frete> ListarTodos() => _fretes;
    }
}
