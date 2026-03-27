using LogisticaMultimodal.TDE.Domain.Interfaces;

namespace LogisticaMultimodal.TDE.Infrastructure.Transportes
{
    public class NavioTransporte : ITransporte
    {
        public decimal CalcularFrete(double peso) => (decimal)(peso * 5.2);
        public string ObterDescricao() => "Transporte Marítimo (Navio)";
    }
}
