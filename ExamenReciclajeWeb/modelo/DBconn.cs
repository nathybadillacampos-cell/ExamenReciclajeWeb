using System.Data.SqlClient;

namespace ExamenReciclajeWeb.modelo
{
    public class DBconn
    {
        public static SqlConnection obtenerConexion()
        {
            SqlConnection conexion =
                new SqlConnection(
                @"Server=(localdb)\MSSQLLocalDB;
                  Database=ExamenReciclaje;
                  Trusted_Connection=True;");

            conexion.Open();

            return conexion;
        }
    }
}