<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ConsultaUsuario.aspx.cs" Inherits="Presentacion.ConsultaUsuario" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Consulta de Usuarios</title>
    <link href="estilos.css" rel="stylesheet" />
</head>

<body>
    <form id="form1" runat="server">

        <div class="contenedor-grande">

            <h2>Lista de Usuarios</h2>

            <asp:GridView ID="gvUsuarios" runat="server"
                CssClass="grid"
                AutoGenerateColumns="False"
                DataKeyNames="Id"
                OnRowEditing="gvUsuarios_RowEditing"
                OnRowCancelingEdit="gvUsuarios_RowCancelingEdit"
                OnRowUpdating="gvUsuarios_RowUpdating"
                OnRowDeleting="gvUsuarios_RowDeleting"
                OnRowDataBound="gvUsuarios_RowDataBound">


                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="ID" ReadOnly="True" />
                    <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                    <%--Validación de fechas--%>
                    <asp:TemplateField HeaderText="Fecha Nacimiento">
                        <ItemTemplate>
                            <%# Eval("FechaNacimiento", "{0:yyyy-MM-dd}") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtFechaNacimiento" runat="server"
                                TextMode="Date"
                                Text='<%# Bind("FechaNacimiento", "{0:yyyy-MM-dd}") %>' />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Sexo" HeaderText="Sexo" />
                    <%--Muestra botones de editado y borrado--%>
                    <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" />

                </Columns>
            </asp:GridView>
            <asp:Button ID="btnVolver" runat="server"
                Text="Volver"
                CssClass="boton-volver"
                PostBackUrl="Usuario.aspx" />

        </div>
    </form>
</body>
</html>

