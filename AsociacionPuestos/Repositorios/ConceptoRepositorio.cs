using System.Data;
using AsociacionPuestos.Models;
using Microsoft.Data.SqlClient;

namespace AsociacionPuestos.Repositorios
{
    public interface IConceptoRepositorio
    {
        List<Concepto> Listar(bool soloActivos);
        Concepto? Obtener(int id);
        int Registrar(Concepto concepto);
        int Actualizar(Concepto concepto);
    }

    public class ConceptoRepositorio : IConceptoRepositorio
    {
        private readonly string _cadena;

        public ConceptoRepositorio(IConfiguration configuration)
        {
            _cadena = configuration.GetConnectionString("CadenaConexion")!;
        }

        public List<Concepto> Listar(bool soloActivos)
        {
            using var cn = new SqlConnection(_cadena);
            using var cmd = new SqlCommand("dbo.usp_ListarConceptos", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@SoloActivos", SqlDbType.Bit).Value = soloActivos;
            return LeerLista(cn, cmd);
        }

        public Concepto? Obtener(int id)
        {
            using var cn = new SqlConnection(_cadena);
            using var cmd = new SqlCommand("dbo.usp_ObtenerConcepto", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@IdConcepto", SqlDbType.Int).Value = id;
            return LeerLista(cn, cmd).FirstOrDefault();
        }

        public int Registrar(Concepto concepto)
        {
            using var cn = new SqlConnection(_cadena);
            using var cmd = new SqlCommand("dbo.usp_RegistrarConcepto", cn) { CommandType = CommandType.StoredProcedure };
            AgregarParametros(cmd, concepto);
            cn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public int Actualizar(Concepto concepto)
        {
            using var cn = new SqlConnection(_cadena);
            using var cmd = new SqlCommand("dbo.usp_ActualizarConcepto", cn) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.Add("@IdConcepto", SqlDbType.Int).Value = concepto.IdConcepto;
            AgregarParametros(cmd, concepto);
            cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = concepto.Activo;
            cn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private static void AgregarParametros(SqlCommand cmd, Concepto concepto)
        {
            cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 60).Value = concepto.Nombre.Trim();
            var importe = cmd.Parameters.Add("@Importe", SqlDbType.Decimal);
            importe.Precision = 10;
            importe.Scale = 2;
            importe.Value = concepto.Importe;
        }

        private static List<Concepto> LeerLista(SqlConnection cn, SqlCommand cmd)
        {
            var lista = new List<Concepto>();
            cn.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Concepto
                {
                    IdConcepto = dr.GetInt32(dr.GetOrdinal("IdConcepto")),
                    Nombre = dr.GetString(dr.GetOrdinal("Nombre")),
                    Importe = dr.GetDecimal(dr.GetOrdinal("Importe")),
                    Activo = dr.GetBoolean(dr.GetOrdinal("Activo"))
                });
            }
            return lista;
        }
    }
}
