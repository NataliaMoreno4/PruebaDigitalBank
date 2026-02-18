using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Presentacion.ServiceReference1;

namespace Presentacion
{
	public partial class Usuario : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{

		}

        protected void btnConsultarUsuarios_Click(object sender, EventArgs e)
        {
            Response.Redirect("ConsultaUsuario.aspx");
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validación de campos
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert",
                    "alert('Por favor, ingrese el nombre del usuario.');", true);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFecha.Text))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert",
                    "alert('Por favor, ingrese la fecha de nacimiento.');", true);
                return;
            }

            if (string.IsNullOrWhiteSpace(ddlSexo.SelectedValue))
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert",
                    "alert('Por favor, seleccione el sexo.');", true);
                return;
            }

            
            UsuarioServiceClient client = new UsuarioServiceClient();
            //Creación del objeto
            UsuarioDTO usuario = new UsuarioDTO();

            usuario.Nombre = txtNombre.Text;
            usuario.FechaNacimiento = DateTime.Parse(txtFecha.Text);
            usuario.Sexo = ddlSexo.SelectedValue;

            client.Agregar(usuario);

            // Mensaje de confirmación
            ClientScript.RegisterStartupScript(this.GetType(), "alert",
                "alert('Usuario guardado correctamente');", true);

            // Limpia los campos 
            txtNombre.Text = "";
            txtFecha.Text = "";
            ddlSexo.SelectedIndex = 0;
        }

    }
}