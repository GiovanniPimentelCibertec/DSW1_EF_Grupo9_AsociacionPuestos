using System.Data;
using AsociacionPuestos.Models;
using Microsoft.Data.SqlClient;

namespace AsociacionPuestos.Repositorios
{
    public interface IPuestoRepositorio
    {
        List<Puesto> Listar(string filtro);
        List<Puesto> ListarPorSocio(int idSocio);
        Puesto? Obtener(int id);
        int Registrar(Puesto puesto);
        int Actualizar(Puesto puesto);
    }

    public class PuestoRepositorio : IPuestoRepositorio
    {
        private readonly string _cadena;

        public PuestoRepositorio(IConfiguration configuration)
        {
            _cadena = configuration.GetConnectionString("CadenaConexion")!;
        }

        public List<Puesto> Listar(string filtro)
        {
            using var cn = new SqlConnection(_cadena);
            using var cmd = new SqlCommand("dbo.usp_ListarPuestos", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@Filtro", SqlDbType.VarChar, 60).Value = filtro;
            return LeerLista(cn, cmd);
        }

        public List<Puesto> ListarPorSocio(int idSocio)
        {
            using var cn = new SqlConnection(_cadena);
            using var cmd = new SqlCommand("dbo.usp_ListarPuestosPorSocio", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@IdSocio", SqlDbType.Int).Value = idSocio;
            return LeerLista(cn, cmd);
        }

        public Puesto? Obtener(int id)
        {
            using var cn = new SqlConnection(_cadena);
            using var cmd = new SqlCommand("dbo.usp_ObtenerPuesto", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@IdPuesto", SqlDbType.Int).Value = id;
            return LeerLista(cn, cmd).FirstOrDefault();
        }

        public int Registrar(Puesto puesto)
        {
            using var cn = new SqlConnection(_cadena);
            using var cmd = new SqlCommand("dbo.usp_RegistrarPuesto", cn) { CommandType = CommandType.StoredProcedure };
            AgregarParametros(cmd, puesto);
            cn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public int Actualizar(Puesto puesto)
        {
            using var cn = new SqlConnection(_cadena);
            using var cmd = new SqlCommand("dbo.usp_ActualizarPuesto", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@IdPuesto", SqlDbType.Int).Value = puesto.IdPuesto;
            AgregarParametros(cmd, puesto);
            cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = puesto.Activo;
            cn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private static void AgregarParametros(SqlCommand cmd, Puesto puesto)
        {
            cmd.Parameters.Add("@Codigo", SqlDbType.VarChar, 10).Value = puesto.Codigo.Trim().ToUpper();
            cmd.Parameters.Add("@Ubicacion", SqlDbType.VarChar, 80).Value = puesto.Ubicacion.Trim();
            cmd.Parameters.Add("@Giro", SqlDbType.VarChar, 60).Value = puesto.Giro.Trim();
            cmd.Parameters.Add("@IdSocio", SqlDbType.Int).Value = (object?)puesto.IdSocio ?? DBNull.Value;
        }

        private static List<Puesto> LeerLista(SqlConnection cn, SqlCommand cmd)
        {
            var lista = new List<Puesto>();
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Puesto
                {
                    IdPuesto = dr.GetInt32(dr.GetOrdinal("IdPuesto")),
                    Codigo = dr.GetString(dr.GetOrdinal("Codigo")),
                    Ubicacion = dr.GetString(dr.GetOrdinal("Ubicacion")),
                    Giro = dr.GetString(dr.GetOrdinal("Giro")),
                    IdSocio = dr.IsDBNull(dr.GetOrdinal("IdSocio")) ? null : dr.GetInt32(dr.GetOrdinal("IdSocio")),
                    Activo = dr.GetBoolean(dr.GetOrdinal("Activo")),
                    Propietario = dr.GetString(dr.GetOrdinal("Propietario"))
                });
            }
            return lista;
        }
    }
}
