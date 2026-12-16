namespace AsociacionPuestos.Models
{
    public class Deuda
    {
        public int IdDeuda { get; set; }
        public int IdPuesto { get; set; }
        public string CodigoPuesto { get; set; } = string.Empty;
        public string Propietario { get; set; } = string.Empty;
        public string Concepto { get; set; } = string.Empty;
        public string Periodo { get; set; } = string.Empty;
        public decimal Importe { get; set; }
        public DateTime FechaEmision { get; set; }
        public string Estado { get; set; } = string.Empty;
    }
}
