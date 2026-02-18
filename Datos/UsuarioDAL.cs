using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;


namespace Datos
{
    public class UsuarioDAL
    {
        private string conexion;

        public UsuarioDAL()
        {
            //var connSettings = ConfigurationManager.ConnectionStrings["UsuarioDB"];
            //if (connSettings == null)
            //{
            //    throw new Exception("No se encontró la cadena de conexión 'UsuarioDB' en Web.config del proyecto que se ejecuta.");
            //}

            conexion = "Data Source=P-LEONARDO;Initial Catalog=UsuarioDB;User ID=sa;Password=123;TrustServerCertificate=True;";
        }

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(conexion);
        }

        public void Agregar(UsuarioDTO usuario)
        {
            using (SqlConnection con = ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("SP_Usuario_CRUD", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Accion", "INSERT");
                cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                cmd.Parameters.AddWithValue("@FechaNacimiento", usuario.FechaNacimiento);
                cmd.Parameters.AddWithValue("@Sexo", usuario.Sexo);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<UsuarioDTO> Consultar()
        {
            List<UsuarioDTO> lista = new List<UsuarioDTO>();

            using (SqlConnection con = ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("SP_Usuario_CRUD", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Accion", "SELECT");

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new UsuarioDTO
                    {
                        Id = (int)dr["Id"],
                        Nombre = dr["Nombre"].ToString(),
                        FechaNacimiento = (DateTime)dr["FechaNacimiento"],
                        Sexo = dr["Sexo"].ToString()
                    });
                }
            }

            return lista;
        }

        public void Eliminar(int id)
        {
            using (SqlConnection con = ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("SP_Usuario_CRUD", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Accion", "DELETE");
                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void Modificar(UsuarioDTO usuario)
        {
            SqlConnection cn = ObtenerConexion();

            SqlCommand cmd = new SqlCommand("SP_Usuario_CRUD", cn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Accion", "UPDATE");
            cmd.Parameters.AddWithValue("@Id", usuario.Id);
            cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
            cmd.Parameters.AddWithValue("@FechaNacimiento", usuario.FechaNacimiento);
            cmd.Parameters.AddWithValue("@Sexo", usuario.Sexo);

            cn.Open();
            cmd.ExecuteNonQuery();
            cn.Close();
        }
    }
}
