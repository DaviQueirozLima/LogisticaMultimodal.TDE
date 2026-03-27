using LogisticaMultimodal.TDE.Domain.Interfaces;

namespace LogisticaMultimodal.TDE.Infrastructure.Transportes
{
    public class AviaoTransporte : ITransporte
    {
        public decimal CalcularFrete(double peso) => (decimal)(peso * 50.0);
        public string ObterDescricao() => "Transporte Aéreo (Avião)";
    }
}
