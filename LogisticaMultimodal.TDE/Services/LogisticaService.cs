using LogisticaMultimodal.TDE.Domain.Interfaces;
using LogisticaMultimodal.TDE.Factories.Base;

namespace LogisticaMultimodal.TDE.Services
{
    public class LogisticaService
    {
        private readonly IFreteRepository _repository;

        public LogisticaService(IFreteRepository repository)
        {
            _repository = repository;
        }

        public void ExecutarSolicitacao(LogisticaFactory factory, string origem, string destino, double peso)
        {
            var frete = factory.ProcessarFrete(origem, destino, peso);
            _repository.Salvar(frete);

            Console.WriteLine("\n--- Detalhes do Frete ---");
            Console.WriteLine($"Transporte: {frete.TipoTransporte}");
            Console.WriteLine($"De: {frete.Origem} Para: {frete.Destino}");
            Console.WriteLine($"Peso: {frete.Peso}kg");
            Console.WriteLine($"Valor: {frete.ValorCalculado:C2}");
            Console.WriteLine("--------------------------\n");
        }
    }
}
