<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Usuario.aspx.cs" Inherits="Presentacion.Usuario" %>

<!DOCTYPE html>
<html>
<head>
    <title>Usuario</title>
    <link href="estilos.css" rel="stylesheet" />
</head>
<body>
    <form runat="server">

        <div class="contenedor">

            <h2>Registro de Usuario</h2>

            <div class="campo">
                <label>Nombre</label>
                <asp:TextBox ID="txtNombre" runat="server" CssClass="textbox" MaxLength="100" />
            </div>
            <div class="campo">
                <label>Fecha nacimiento</label>
                <asp:TextBox ID="txtFecha" runat="server" TextMode="Date" CssClass="textbox" />
            </div>
            <div class="campo">
                <label>Sexo</label>
                <asp:DropDownList ID="ddlSexo" runat="server" CssClass="textbox">
                    <asp:ListItem Value="" Selected="True" Disabled="True">-- Seleccione --</asp:ListItem>
                    <asp:ListItem Value="M">Masculino</asp:ListItem>
                    <asp:ListItem Value="F">Femenino</asp:ListItem>
                </asp:DropDownList>
            </div>

            <asp:Button ID="btnGuardar" runat="server"
                Text="Guardar Usuario"
                CssClass="boton"
                OnClick="btnGuardar_Click" />

            <asp:Button ID="btnConsultarUsuarios" runat="server"
                Text="Consultar Usuarios"
                CssClass="boton boton-secundario"
                OnClick="btnConsultarUsuarios_Click" />
        </div>
    </form>
</body>
</html>
