using System.Data;
using AsociacionPuestos.Models;
using Microsoft.Data.SqlClient;

namespace AsociacionPuestos.Repositorios
{
    public interface ISocioRepositorio
    {
        List<Socio> Listar(string filtro);
        Socio? Obtener(int id);
        int Registrar(Socio socio);
        int Actualizar(Socio socio);
    }

    public class SocioRepositorio : ISocioRepositorio
    {
        private readonly string _cadena;

        public SocioRepositorio(IConfiguration configuration)
        {
            _cadena = configuration.GetConnectionString("CadenaConexion")!;
        }

        public List<Socio> Listar(string filtro)
        {
            var lista = new List<Socio>();
            using var cn = new SqlConnection(_cadena);
            using var cmd = new SqlCommand("dbo.usp_ListarSocios", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@Filtro", SqlDbType.VarChar, 60).Value = filtro;
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(Mapear(dr));
            }
            return lista;
        }

        public Socio? Obtener(int id)
        {
            using var cn = new SqlConnection(_cadena);
            using var cmd = new SqlCommand("dbo.usp_ObtenerSocio", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@IdSocio", SqlDbType.Int).Value = id;
            cn.Open();
            using var dr = cmd.ExecuteReader();
            return dr.Read() ? Mapear(dr) : null;
        }

        // Devuelve el id nuevo o -1 si el DNI ya existe
        public int Registrar(Socio socio)
        {
            using var cn = new SqlConnection(_cadena);
            using var cmd = new SqlCommand("dbo.usp_RegistrarSocio", cn) { CommandType = CommandType.StoredProcedure };
            AgregarParametros(cmd, socio);
            cn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public int Actualizar(Socio socio)
        {
            using var cn = new SqlConnection(_cadena);
            using var cmd = new SqlCommand("dbo.usp_ActualizarSocio", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@IdSocio", SqlDbType.Int).Value = socio.IdSocio;
            AgregarParametros(cmd, socio);
            cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = socio.Activo;
            cn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private static void AgregarParametros(SqlCommand cmd, Socio socio)
        {
            cmd.Parameters.Add("@Dni", SqlDbType.Char, 8).Value = socio.Dni.Trim();
            cmd.Parameters.Add("@Nombres", SqlDbType.VarChar, 60).Value = socio.Nombres.Trim();
            cmd.Parameters.Add("@Apellidos", SqlDbType.VarChar, 60).Value = socio.Apellidos.Trim();
            cmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 15).Value = (object?)socio.Telefono?.Trim() ?? DBNull.Value;
            cmd.Parameters.Add("@Direccion", SqlDbType.VarChar, 120).Value = (object?)socio.Direccion?.Trim() ?? DBNull.Value;
        }

        private static Socio Mapear(SqlDataReader dr)
        {
            return new Socio
            {
                IdSocio = dr.GetInt32(dr.GetOrdinal("IdSocio")),
                Dni = dr.GetString(dr.GetOrdinal("Dni")),
                Nombres = dr.GetString(dr.GetOrdinal("Nombres")),
                Apellidos = dr.GetString(dr.GetOrdinal("Apellidos")),
                Telefono = dr.IsDBNull(dr.GetOrdinal("Telefono")) ? null : dr.GetString(dr.GetOrdinal("Telefono")),
                Direccion = dr.IsDBNull(dr.GetOrdinal("Direccion")) ? null : dr.GetString(dr.GetOrdinal("Direccion")),
                Activo = dr.GetBoolean(dr.GetOrdinal("Activo")),
                CantidadPuestos = dr.GetInt32(dr.GetOrdinal("CantidadPuestos"))
            };
        }
    }
}
