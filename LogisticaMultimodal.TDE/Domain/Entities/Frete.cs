namespace LogisticaMultimodal.TDE.Domain.Entities
{
    public class Frete
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Origem { get; set; } = string.Empty;
        public string Destino { get; set; } = string.Empty;
        public double Peso { get; set; }
        public string TipoTransporte { get; set; } = string.Empty;
        public decimal ValorCalculado { get; set; }
        public DateTime DataSolicitacao { get; set; } = DateTime.Now;
    }
}
