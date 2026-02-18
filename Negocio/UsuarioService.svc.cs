using Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace Negocio
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Service1.svc or Service1.svc.cs at the Solution Explorer and start debugging.
    public class UsuarioService : IUsuarioService
    {
        UsuarioDAL dal = new UsuarioDAL();

        public void Agregar(UsuarioDTO usuario)
        {
            dal.Agregar(usuario);
        }

        public List<UsuarioDTO> Consultar()
        {
            return dal.Consultar();
        }

        public void Eliminar(int id)
        {
            dal.Eliminar(id);
        }
        public void Modificar(UsuarioDTO usuario)
        {
            dal.Modificar(usuario);
        }

    }
}
