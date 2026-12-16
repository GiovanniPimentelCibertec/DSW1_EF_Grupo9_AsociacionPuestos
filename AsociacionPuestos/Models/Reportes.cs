namespace AsociacionPuestos.Models
{
    public class FilaCaja
    {
        public int IdPago { get; set; }
        public DateTime Fecha { get; set; }
        public string Cajero { get; set; } = string.Empty;
        public string CodigoPuesto { get; set; } = string.Empty;
        public string Propietario { get; set; } = string.Empty;
        public string Concepto { get; set; } = string.Empty;
        public string Periodo { get; set; } = string.Empty;
        public decimal Importe { get; set; }
    }

    public class FilaDeudaSocio
    {
        public int IdDeuda { get; set; }
        public string CodigoPuesto { get; set; } = string.Empty;
        public string Concepto { get; set; } = string.Empty;
        public string Periodo { get; set; } = string.Empty;
        public decimal Importe { get; set; }
        public string Estado { get; set; } = string.Empty;
        public int? IdPago { get; set; }
        public DateTime? FechaPago { get; set; }
    }
}
