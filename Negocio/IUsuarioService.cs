using Datos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace Negocio
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IService1" in both code and config file together.
    [ServiceContract]
    public interface IUsuarioService
    {
        [OperationContract]
        void Agregar(UsuarioDTO usuario);

        [OperationContract]
        List<UsuarioDTO> Consultar();

        [OperationContract]
        void Eliminar(int id);

        [OperationContract]
        void Modificar(UsuarioDTO usuario);
    }
}
