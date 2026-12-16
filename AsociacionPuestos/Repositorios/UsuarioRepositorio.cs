using System.Data;
using AsociacionPuestos.Models;
using Microsoft.Data.SqlClient;

namespace AsociacionPuestos.Repositorios
{
    public interface IUsuarioRepositorio
    {
        UsuarioSesion? Validar(string login, string clave);
    }

    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly string _cadena;

        public UsuarioRepositorio(IConfiguration configuration)
        {
            _cadena = configuration.GetConnectionString("CadenaConexion")!;
        }

        public UsuarioSesion? Validar(string login, string clave)
        {
            using var cn = new SqlConnection(_cadena);
            using var cmd = new SqlCommand("dbo.usp_ValidarUsuario", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@Login", SqlDbType.VarChar, 30).Value = login;
            cmd.Parameters.Add("@Clave", SqlDbType.VarChar, 50).Value = clave;
            cn.Open();
            using var dr = cmd.ExecuteReader();
            if (!dr.Read())
            {
                return null;
            }
            return new UsuarioSesion
            {
                IdUsuario = dr.GetInt32(dr.GetOrdinal("IdUsuario")),
                Login = dr.GetString(dr.GetOrdinal("Login")),
                Nombre = dr.GetString(dr.GetOrdinal("Nombre")),
                Perfil = dr.GetString(dr.GetOrdinal("Perfil"))
            };
        }
    }
}
