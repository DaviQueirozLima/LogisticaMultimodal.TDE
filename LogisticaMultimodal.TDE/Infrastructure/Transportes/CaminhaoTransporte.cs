using LogisticaMultimodal.TDE.Domain.Interfaces;

namespace LogisticaMultimodal.TDE.Infrastructure.Transportes
{
    public class CaminhaoTransporte : ITransporte
    {
        public decimal CalcularFrete(double peso) => (decimal)(peso * 10.5);

        public string ObterDescricao() => "Transporte Terrestre (Caminhão)";
    }
}
 