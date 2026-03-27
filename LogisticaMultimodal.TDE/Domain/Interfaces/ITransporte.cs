namespace LogisticaMultimodal.TDE.Domain.Interfaces
{
    public interface ITransporte
    {
        decimal CalcularFrete(double peso);
        string ObterDescricao();
    }
}
