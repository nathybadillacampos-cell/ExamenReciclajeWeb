using System;
using System.Drawing;
using ExamenReciclajeWeb.logica;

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
            }
        }

        private void CargarGrid()
        {
            gvReciclaje.DataSource =
                logica_reciclaje.ObtenerReciclajes();

            gvReciclaje.DataBind();
        }

        protected void btnGuardar_Click(
            object sender,
            EventArgs e)
        {
            string nombre =
                txtNombre.Text;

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
                    "❌ Error al guardar los datos";
            }
        }
    }
}