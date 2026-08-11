<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Reciclaje.aspx.cs"
    Inherits="ExamenReciclajeWeb.vista.Reciclaje" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Sistema de Gestión de Reciclaje</title>

    <style>

        body {
            font-family: 'Segoe UI', Arial, sans-serif;
            background: linear-gradient(to right, #e8f5e9, #f1f8e9);
            margin: 0;
            padding: 0;
        }

        .contenedor {
            width: 1000px;
            margin: 40px auto;
            background: white;
            padding: 40px;
            border-radius: 20px;
            box-shadow: 0px 5px 20px rgba(0,0,0,0.20);
        }

        h1 {
            text-align: center;
            color: #2e7d32;
            font-size: 60px;
            margin-bottom: 20px;
        }

        .subtitulo {
            text-align: center;
            color: #666;
            font-size: 22px;
            margin-bottom: 35px;
        }

        .etiqueta {
            display: block;
            font-size: 22px;
            font-weight: bold;
            margin-bottom: 10px;
            color: #263238;
        }

        .caja {
            width: 100%;
            padding: 15px;
            font-size: 20px;
            border-radius: 10px;
            border: 1px solid #bdbdbd;
            margin-bottom: 25px;
            box-sizing: border-box;
        }

        .boton {
            width: 100%;
            background-color: #2e7d32;
            color: white;
            border: none;
            padding: 18px;
            font-size: 24px;
            font-weight: bold;
            border-radius: 12px;
            cursor: pointer;
        }

        .boton:hover {
            background-color: #1b5e20;
        }

        .botonHistorial {
            width: 100%;
            background-color: #2e7d32;
            color: white;
            border: none;
            padding: 18px;
            font-size: 24px;
            font-weight: bold;
            border-radius: 12px;
            cursor: pointer;
            margin-top: 15px;
        }

        .botonHistorial:hover {
            background-color: #1b5e20;
        }

        .mensaje {
            display: block;
            margin-top: 25px;
            text-align: center;
            font-size: 24px;
            font-weight: bold;
            color: green;
        }

        .tituloGrid {
            margin-top: 40px;
            margin-bottom: 20px;
            color: #2e7d32;
            font-size: 35px;
            font-weight: bold;
            text-align: center;
        }

        .grid {
            width: 100%;
            font-size: 18px;
        }

        .grid th {
            background-color: #2e7d32;
            color: white;
            padding: 10px;
            text-align: center;
        }

        .grid td {
            padding: 10px;
            text-align: center;
        }

        .footer {
            margin-top: 30px;
            text-align: center;
            color: #666;
            font-size: 18px;
        }

    </style>

    <script type="text/javascript">

        function mostrarHistorial() {

            var historial =
                document.getElementById("divHistorial");

            if (historial.style.display === "none") {
                historial.style.display = "block";
            }
            else {
                historial.style.display = "none";
            }

            return false;
        }

    </script>

</head>

<body>

<form id="form1" runat="server">

    <div class="contenedor">

        <h1>♻ Sistema de Gestión de Reciclaje</h1>

        <div class="subtitulo">
            Registro de materiales reciclables y control ambiental
        </div>

        <label class="etiqueta">
            Nombre del Usuario
        </label>

        <asp:TextBox
            ID="txtNombre"
            runat="server"
            CssClass="caja">
        </asp:TextBox>

        <label class="etiqueta">
            Número de Casa
        </label>

        <asp:TextBox
            ID="txtCasa"
            runat="server"
            CssClass="caja">
        </asp:TextBox>

        <label class="etiqueta">
            Tipo de Material
        </label>

        <asp:DropDownList
            ID="ddlTipo"
            runat="server"
            CssClass="caja">
        </asp:DropDownList>

        <label class="etiqueta">
            Cantidad Reciclada (KG)
        </label>

        <asp:TextBox
            ID="txtCantidad"
            runat="server"
            CssClass="caja">
        </asp:TextBox>

        <asp:Button
            ID="btnGuardar"
            runat="server"
            Text="💾 Guardar Reciclaje"
            CssClass="boton"
            OnClick="btnGuardar_Click" />

        <asp:Label
            ID="lblMensaje"
            runat="server"
            CssClass="mensaje">
        </asp:Label>

        <div class="tituloGrid">
            📊 Historial de Reciclaje
        </div>

        <asp:Button
            ID="btnMostrarHistorial"
            runat="server"
            Text="📋 Desplegar Historial de Reciclaje"
            CssClass="botonHistorial"
            OnClientClick="return mostrarHistorial();" />

        <br />
        <br />

        <div id="divHistorial" style="display:none;">

            <asp:GridView
                ID="gvReciclaje"
                runat="server"
                CssClass="grid"
                Width="100%"
                AutoGenerateColumns="true"
                GridLines="Both">
            </asp:GridView>

        </div>

        <div class="footer">
            Examen Final • Gestión Ambiental y Reciclaje
        </div>

    </div>

</form>

</body>
</html>