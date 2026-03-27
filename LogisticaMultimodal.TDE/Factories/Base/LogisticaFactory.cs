using LogisticaMultimodal.TDE.Domain.Entities;
using LogisticaMultimodal.TDE.Domain.Interfaces;

namespace LogisticaMultimodal.TDE.Factories.Base
{
    public abstract class LogisticaFactory
    {
        public abstract ITransporte CriarTransporte();

        public Frete ProcessarFrete(string origem, string destino, double peso)
        {
            var transporte = CriarTransporte(); 
            var valor = transporte.CalcularFrete(peso);

            return new Frete
            {
                Origem = origem,
                Destino = destino,
                Peso = peso,
                TipoTransporte = transporte.ObterDescricao(),
                ValorCalculado = valor
            };
        }
    }
}
