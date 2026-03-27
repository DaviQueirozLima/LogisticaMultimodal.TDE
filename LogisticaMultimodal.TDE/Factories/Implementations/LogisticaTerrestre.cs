using LogisticaMultimodal.TDE.Domain.Interfaces;
using LogisticaMultimodal.TDE.Factories.Base;
using LogisticaMultimodal.TDE.Infrastructure.Transportes;

namespace LogisticaMultimodal.TDE.Factories.Implementations
{
    public class LogisticaTerrestre : LogisticaFactory
    {
        public override ITransporte CriarTransporte() => new CaminhaoTransporte();
    }
}
