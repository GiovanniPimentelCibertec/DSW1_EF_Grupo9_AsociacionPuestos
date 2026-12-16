using System.Data;
using AsociacionPuestos.Models;
using Microsoft.Data.SqlClient;

namespace AsociacionPuestos.Repositorios
{
    public interface IPagoRepositorio
    {
        int Registrar(int idUsuario, List<int> idsDeudas);
        List<FilaCaja> ReporteCaja(DateTime desde, DateTime hasta);
    }

    public class PagoRepositorio : IPagoRepositorio
    {
        private readonly string _cadena;

        public PagoRepositorio(IConfiguration configuration)
        {
            _cadena = configuration.GetConnectionString("CadenaConexion")!;
        }

        // Devuelve el id del pago, -1 si algún ítem ya estaba pagado o -2 si no se mandó ninguno
        public int Registrar(int idUsuario, List<int> idsDeudas)
        {
            using var cn = new SqlConnection(_cadena);
            using var cmd = new SqlCommand("dbo.usp_RegistrarPago", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
            cmd.Parameters.Add("@IdsDeudas", SqlDbType.VarChar, -1).Value = string.Join(",", idsDeudas);
            cn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public List<FilaCaja> ReporteCaja(DateTime desde, DateTime hasta)
        {
            var lista = new List<FilaCaja>();
            using var cn = new SqlConnection(_cadena);
            using var cmd = new SqlCommand("dbo.usp_ReporteCaja", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@Desde", SqlDbType.Date).Value = desde.Date;
            cmd.Parameters.Add("@Hasta", SqlDbType.Date).Value = hasta.Date;
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new FilaCaja
                {
                    IdPago = dr.GetInt32(dr.GetOrdinal("IdPago")),
                    Fecha = dr.GetDateTime(dr.GetOrdinal("Fecha")),
                    Cajero = dr.GetString(dr.GetOrdinal("Cajero")),
                    CodigoPuesto = dr.GetString(dr.GetOrdinal("CodigoPuesto")),
                    Propietario = dr.GetString(dr.GetOrdinal("Propietario")),
                    Concepto = dr.GetString(dr.GetOrdinal("Concepto")),
                    Periodo = dr.GetString(dr.GetOrdinal("Periodo")),
                    Importe = dr.GetDecimal(dr.GetOrdinal("Importe"))
                });
            }
            return lista;
        }
    }
}
