using System.Data;
using System.Data.SqlClient;
using ExamenReciclajeWeb.modelo;

namespace ExamenReciclajeWeb.logica
{
    public class logica_reciclaje
    {
        public static int AgregarReciclaje(
            string nombre,
            int casa,
            int tipo,
            float cantidad)
        {
            int retorno = 0;

            SqlConnection Conn = new SqlConnection();

            try
            {
                using (Conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd =
                        new SqlCommand(
                            "sp_agregarReciclaje",
                            Conn);

                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.Add(
                        new SqlParameter("@nombre", nombre));

                    cmd.Parameters.Add(
                        new SqlParameter("@casa", casa));

                    cmd.Parameters.Add(
                        new SqlParameter("@idTipo", tipo));

                    cmd.Parameters.Add(
                        new SqlParameter("@cantidad", cantidad));

                    retorno = cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                retorno = -1;
            }
            finally
            {
                Conn.Close();
                Conn.Dispose();
            }

            return retorno;
        }

        public static DataTable ObtenerReciclajes()
        {
            DataTable dt = new DataTable();

            SqlConnection Conn = new SqlConnection();

            try
            {
                using (Conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd =
                        new SqlCommand(
                            "sp_listarReciclaje",
                            Conn);

                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    SqlDataAdapter da =
                        new SqlDataAdapter(cmd);

                    da.Fill(dt);
                }
            }
            catch
            {
            }
            finally
            {
                Conn.Close();
                Conn.Dispose();
            }

            return dt;
        }

        public static int CanjearRecompensa(
            string nombre,
            string recompensa,
            int puntos)
        {
            int retorno = 0;

            SqlConnection Conn = new SqlConnection();

            try
            {
                using (Conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd =
                        new SqlCommand(
                            "sp_canjearRecompensa",
                            Conn);

                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.Add(
                        new SqlParameter(
                            "@nombre",
                            nombre));

                    cmd.Parameters.Add(
                        new SqlParameter(
                            "@recompensa",
                            recompensa));

                    cmd.Parameters.Add(
                        new SqlParameter(
                            "@puntosGastados",
                            puntos));

                    retorno =
                        cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                retorno = -1;
            }
            finally
            {
                Conn.Close();
                Conn.Dispose();
            }

            return retorno;
        }
    }
}