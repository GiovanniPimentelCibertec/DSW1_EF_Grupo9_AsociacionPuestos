using System.Data;
using AsociacionPuestos.Models;
using Microsoft.Data.SqlClient;

namespace AsociacionPuestos.Repositorios
{
    public interface IDeudaRepositorio
    {
        List<Deuda> Listar(string estado, string periodo, string filtro);
        Deuda? Obtener(int id);
        List<Deuda> PendientesPorPuesto(int idPuesto);
        int Generar(List<int> idsPuestos, List<int> idsConceptos, string periodo);
        List<FilaDeudaSocio> ReportePorSocio(int idSocio);
    }

    public class DeudaRepositorio : IDeudaRepositorio
    {
        private readonly string _cadena;

        public DeudaRepositorio(IConfiguration configuration)
        {
            _cadena = configuration.GetConnectionString("CadenaConexion")!;
        }

        public List<Deuda> Listar(string estado, string periodo, string filtro)
        {
            using var cn = new SqlConnection(_cadena);
            using var cmd = new SqlCommand("dbo.usp_ListarDeudas", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 10).Value = estado;
            cmd.Parameters.Add("@Periodo", SqlDbType.VarChar, 7).Value = periodo;
            cmd.Parameters.Add("@Filtro", SqlDbType.VarChar, 60).Value = filtro;
            return LeerLista(cn, cmd);
        }

        public Deuda? Obtener(int id)
        {
            using var cn = new SqlConnection(_cadena);
            using var cmd = new SqlCommand("dbo.usp_ObtenerDeuda", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@IdDeuda", SqlDbType.Int).Value = id;
            return LeerLista(cn, cmd).FirstOrDefault();
        }

        public List<Deuda> PendientesPorPuesto(int idPuesto)
        {
            using var cn = new SqlConnection(_cadena);
            using var cmd = new SqlCommand("dbo.usp_DeudasPendientesPorPuesto", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@IdPuesto", SqlDbType.Int).Value = idPuesto;
            return LeerLista(cn, cmd);
        }

        // Sirve para la deuda de un puesto y también para la masiva
        public int Generar(List<int> idsPuestos, List<int> idsConceptos, string periodo)
        {
            using var cn = new SqlConnection(_cadena);
            using var cmd = new SqlCommand("dbo.usp_GenerarDeudas", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@IdsPuestos", SqlDbType.VarChar, -1).Value = string.Join(",", idsPuestos);
            cmd.Parameters.Add("@IdsConceptos", SqlDbType.VarChar, -1).Value = string.Join(",", idsConceptos);
            cmd.Parameters.Add("@Periodo", SqlDbType.Char, 7).Value = periodo;
            cn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public List<FilaDeudaSocio> ReportePorSocio(int idSocio)
        {
            var lista = new List<FilaDeudaSocio>();
            using var cn = new SqlConnection(_cadena);
            using var cmd = new SqlCommand("dbo.usp_ReporteDeudasSocio", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@IdSocio", SqlDbType.Int).Value = idSocio;
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new FilaDeudaSocio
                {
                    IdDeuda = dr.GetInt32(dr.GetOrdinal("IdDeuda")),
                    CodigoPuesto = dr.GetString(dr.GetOrdinal("CodigoPuesto")),
                    Concepto = dr.GetString(dr.GetOrdinal("Concepto")),
                    Periodo = dr.GetString(dr.GetOrdinal("Periodo")),
                    Importe = dr.GetDecimal(dr.GetOrdinal("Importe")),
                    Estado = dr.GetString(dr.GetOrdinal("Estado")),
                    IdPago = dr.IsDBNull(dr.GetOrdinal("IdPago")) ? null : dr.GetInt32(dr.GetOrdinal("IdPago")),
                    FechaPago = dr.IsDBNull(dr.GetOrdinal("FechaPago")) ? null : dr.GetDateTime(dr.GetOrdinal("FechaPago"))
                });
            }
            return lista;
        }

        private static List<Deuda> LeerLista(SqlConnection cn, SqlCommand cmd)
        {
            var lista = new List<Deuda>();
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Deuda
                {
                    IdDeuda = dr.GetInt32(dr.GetOrdinal("IdDeuda")),
                    IdPuesto = dr.GetInt32(dr.GetOrdinal("IdPuesto")),
                    CodigoPuesto = dr.GetString(dr.GetOrdinal("CodigoPuesto")),
                    Propietario = dr.GetString(dr.GetOrdinal("Propietario")),
                    Concepto = dr.GetString(dr.GetOrdinal("Concepto")),
                    Periodo = dr.GetString(dr.GetOrdinal("Periodo")),
                    Importe = dr.GetDecimal(dr.GetOrdinal("Importe")),
                    FechaEmision = dr.GetDateTime(dr.GetOrdinal("FechaEmision")),
                    Estado = dr.GetString(dr.GetOrdinal("Estado"))
                });
            }
            return lista;
        }
    }
}
