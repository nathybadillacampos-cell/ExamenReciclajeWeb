using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using ExamenReciclajeWeb.modelo;

namespace ExamenReciclajeWeb.logica
{
    public class logica_tipo
    {
        public static List<cls_tipo> tipos =
            new List<cls_tipo>();

        public static List<cls_tipo> ObtenerTipos()
        {
            tipos.Clear();

            SqlConnection Conn = new SqlConnection();

            try
            {
                using (Conn = DBconn.obtenerConexion())
                {
                    SqlCommand cmd =
                        new SqlCommand(
                            "sp_listatipos",
                            Conn);

                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    using (SqlDataReader reader =
                        cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cls_tipo tipo =
                                new cls_tipo();

                            tipo.id =
                                reader.GetInt32(0);

                            tipo.nombre =
                                reader.GetString(1);

                            tipos.Add(tipo);
                        }
                    }
                }
            }
            catch
            {
                return tipos;
            }

            return tipos;
        }
    }
}