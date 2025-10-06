using System;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace SistemaEscolarModerno
{
    public static class ConexionBD
    {
        // Lee la cadena de conexión desde App.config
        private static readonly string _cadena =
            ConfigurationManager.ConnectionStrings["InstitutoAurora"]?.ConnectionString
            ?? throw new InvalidOperationException("No se encontró la cadena 'InstitutoAurora' en App.config.");

        // Devuelve una conexión lista para usar
        public static SqlConnection CrearConexion()
        {
            return new SqlConnection(_cadena);
        }

        // Prueba de conexión (abre y cierra)
        public static void ProbarConexion()
        {
            using (var con = CrearConexion())
            {
                con.Open();
                con.Close();
            }
        }

        // Ejecuta consultas SELECT y devuelve DataTable
        public static DataTable EjecutarConsulta(string sql, params SqlParameter[] parametros)
        {
            using (var con = CrearConexion())
            using (var cmd = new SqlCommand(sql, con))
            {
                if (parametros != null && parametros.Length > 0)
                    cmd.Parameters.AddRange(parametros);

                using (var da = new SqlDataAdapter(cmd))
                {
                    var tabla = new DataTable();
                    da.Fill(tabla);
                    return tabla;
                }
            }
        }

        // Ejecuta INSERT, UPDATE, DELETE
        public static int EjecutarNonQuery(string sql, params SqlParameter[] parametros)
        {
            using (var con = CrearConexion())
            using (var cmd = new SqlCommand(sql, con))
            {
                if (parametros != null && parametros.Length > 0)
                    cmd.Parameters.AddRange(parametros);

                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // Ejecuta consultas que devuelven un solo valor (por ejemplo COUNT)
        public static object EjecutarEscalar(string sql, params SqlParameter[] parametros)
        {
            using (var con = CrearConexion())
            using (var cmd = new SqlCommand(sql, con))
            {
                if (parametros != null && parametros.Length > 0)
                    cmd.Parameters.AddRange(parametros);

                con.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}
