using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using ExamenReciclajeWeb.logica;
using ExamenReciclajeWeb.modelo;

namespace ExamenReciclajeWeb.vista
{
    public partial class Reciclaje : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ddlTipo.Items.Add("Plastico");
                ddlTipo.Items.Add("Vidrio");
                ddlTipo.Items.Add("Carton");
                ddlTipo.Items.Add("Metal");

                CargarGrid();
                CargarRecompensas();
            }
        }

        private void CargarGrid()
        {
            gvReciclaje.DataSource =
                logica_reciclaje.ObtenerReciclajes();

            gvReciclaje.DataBind();
        }

        private void CargarRecompensas()
        {
            ddlRecompensa.Items.Clear();

            ddlRecompensa.Items.Add("Vale ₡1000");
            ddlRecompensa.Items.Add("Vale ₡2500");
            ddlRecompensa.Items.Add("Vale ₡5000");
            ddlRecompensa.Items.Add("Vale ₡10000");
        }

        protected void btnGuardar_Click(
            object sender,
            EventArgs e)
        {
            string nombre = txtNombre.Text;

            int casa =
                Convert.ToInt32(txtCasa.Text);

            int tipo =
                ddlTipo.SelectedIndex + 1;

            float cantidad =
                float.Parse(txtCantidad.Text);

            int respuesta =
                logica_reciclaje.AgregarReciclaje(
                    nombre,
                    casa,
                    tipo,
                    cantidad);

            if (respuesta > -1)
            {
                lblMensaje.ForeColor =
                    Color.Green;

                lblMensaje.Text =
                    "✅ Datos guardados correctamente. Puntos obtenidos: "
                    + (cantidad * 10);

                CargarGrid();

                txtNombre.Text = "";
                txtCasa.Text = "";
                txtCantidad.Text = "";

                ddlTipo.SelectedIndex = 0;
            }
            else
            {
                lblMensaje.ForeColor =
                    Color.Red;

                lblMensaje.Text =
                    "❌ Error al guardar";
            }
        }

        protected void btnCanjear_Click(
            object sender,
            EventArgs e)
        {
            SqlConnection conn =
                DBconn.obtenerConexion();

            SqlCommand cmd =
                new SqlCommand(
                    "sp_buscarUsuario",
                    conn);

            cmd.CommandType =
                CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue(
                "@nombre",
                txtUsuarioCanje.Text);

            SqlDataReader dr =
                cmd.ExecuteReader();

            int puntosUsuario = 0;

            if (dr.Read())
            {
                puntosUsuario =
                    Convert.ToInt32(
                        dr["puntos"]);
            }
            else
            {
                lblCanje.ForeColor =
                    Color.Red;

                lblCanje.Text =
                    "❌ Usuario no encontrado";

                conn.Close();
                return;
            }

            dr.Close();

            int puntosNecesarios = 100;
            string recompensa = "Vale ₡1000";

            if (ddlRecompensa.SelectedIndex == 1)
            {
                puntosNecesarios = 250;
                recompensa = "Vale ₡2500";
            }

            if (ddlRecompensa.SelectedIndex == 2)
            {
                puntosNecesarios = 500;
                recompensa = "Vale ₡5000";
            }

            if (ddlRecompensa.SelectedIndex == 3)
            {
                puntosNecesarios = 1000;
                recompensa = "Vale ₡10000";
            }

            if (puntosUsuario >= puntosNecesarios)
            {
                conn.Close();

                int resultado =
                    logica_reciclaje.CanjearRecompensa(
                        txtUsuarioCanje.Text,
                        recompensa,
                        puntosNecesarios);

                int puntosRestantes =
                    puntosUsuario - puntosNecesarios;

                lblCanje.ForeColor =
                    Color.Green;

                lblCanje.Text =
                    "✅ Recompensa canjeada exitosamente. " +
                    "Se descontaron " +
                    puntosNecesarios +
                    " puntos. Saldo actual: " +
                    puntosRestantes +
                    " puntos.";
            }
            else
            {
                lblCanje.ForeColor =
                    Color.Red;

                lblCanje.Text =
                    "❌ Puntos insuficientes. Usuario posee "
                    + puntosUsuario +
                    " puntos.";
            }

            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }
    }
}