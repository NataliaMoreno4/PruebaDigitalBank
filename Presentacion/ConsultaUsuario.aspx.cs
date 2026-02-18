using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Presentacion.ServiceReference1;

namespace Presentacion
{
	public partial class ConsultaUsuario : System.Web.UI.Page
	{
        UsuarioServiceClient client = new UsuarioServiceClient();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarUsuarios();
            }
        }

        //Consulta de usuarios por medio del servicio de consulta
        private void CargarUsuarios()
        {
            gvUsuarios.DataSource = client.Consultar();
            gvUsuarios.DataBind();
        }
        //Edición de usuario 
        protected void gvUsuarios_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
        {
            gvUsuarios.EditIndex = e.NewEditIndex;
            CargarUsuarios();
        }

        //Cancelación del modo edición
        protected void gvUsuarios_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
        {
            gvUsuarios.EditIndex = -1;
            CargarUsuarios();
        }
        //Actualización de usuario por medio del servicio de modificación
        protected void gvUsuarios_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
        {
            int id = Convert.ToInt32(gvUsuarios.DataKeys[e.RowIndex].Value);

            string nombre = ((System.Web.UI.WebControls.TextBox)
                gvUsuarios.Rows[e.RowIndex].Cells[1].Controls[0]).Text;

            TextBox txtFechaNacimiento = (TextBox)gvUsuarios.Rows[e.RowIndex].FindControl("txtFechaNacimiento");
            DateTime fecha = Convert.ToDateTime(txtFechaNacimiento.Text);

            string sexo = ((System.Web.UI.WebControls.TextBox)
                gvUsuarios.Rows[e.RowIndex].Cells[3].Controls[0]).Text;

            UsuarioDTO usuario = new UsuarioDTO();
            usuario.Id = id;
            usuario.Nombre = nombre;
            usuario.FechaNacimiento = fecha;
            usuario.Sexo = sexo;

            client.Modificar(usuario);

            gvUsuarios.EditIndex = -1;
            CargarUsuarios();
        }
        // Validación para proceso de eliminación de datos
        protected void gvUsuarios_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton btnEliminar = (LinkButton)e.Row.Cells[4].Controls[2];

                btnEliminar.Attributes.Add("onclick",
                    "return confirm('¿Está seguro que desea eliminar este usuario?');");
            }
        }
        // El método de cancelación se ejecuta cuando el usuario confirma la eliminación
        protected void gvUsuarios_RowDeleting(object sender, System.Web.UI.WebControls.GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(gvUsuarios.DataKeys[e.RowIndex].Value);

            client.Eliminar(id);
            CargarUsuarios();
        }
    }
}