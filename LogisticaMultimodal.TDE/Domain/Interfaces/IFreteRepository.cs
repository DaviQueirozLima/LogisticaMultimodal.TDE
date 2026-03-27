using LogisticaMultimodal.TDE.Domain.Entities;

namespace LogisticaMultimodal.TDE.Domain.Interfaces
{
    public interface IFreteRepository
    {
        void Salvar(Frete frete);
        IEnumerable<Frete> ListarTodos();
    }
}
