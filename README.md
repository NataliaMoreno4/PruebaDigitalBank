# Proyecto Gestión de Usuarios

## Descripción General

Este proyecto es un sistema de gestión de usuarios desarrollado en **.NET** siguiendo una arquitectura por capas. Permite registrar, consultar, modificar y eliminar usuarios mediante servicio WCF y una interfaz web.

---

El proyecto incluye tres capas principales:

- **Capa de Presentación (Web)**: Interfaz para interactuar con los usuarios.
- **Capa de Negocios (WCF Service)**: Lógica de negocio y comunicación con la base de datos.
- **Capa de Datos**: Acceso a la base de datos mediante procedimientos almacenados. La configuración de la cadena de conexión se encuentra en esta capa, dentro del archivo **UsuarioDAL**.

---

## Tecnologías utilizadas
- **.NET**  
- **WCF (Windows Communication Foundation)**  
- **ASP.NET Web Forms**  
- **SQL Server**  
- **Procedimientos almacenados** 

---

## Arquitectura del sistema

### 1. Capa de Presentación
- **Página “Usuario”**
  - Campos:
    - Nombre (campo de texto con máximo 100 carácteres de longitud)  
    - Fecha de nacimiento (tipo calendario)  
    - Sexo (DropDownList: 'M' / 'F')  
- **Página “Usuario Consulta”**
  - Tabla que muestra los usuarios registrados.  
  - Acciones disponibles: Editar y Eliminar  

- Incluye **validaciones y confirmaciones**:
  - Al agregar un usuario, se verifica que los tres campos estén completos antes de registrar la información.  
  - Se muestra un mensaje confirmando que el usuario fue agregado correctamente o indicando si falta información.  
  - Al eliminar un usuario, se solicita confirmación mediante una pregunta antes de realizar la eliminación.  

### 2. Capa de Negocios – Servicio WCF
- Métodos:
  - `Agregar(Usuario usuario)`  
  - `Modificar(Usuario usuario)`  
  - `Consultar()`  
  - `Eliminar(int idUsuario)`  

### 3. Capa de Datos
- **Tabla Usuarios:** Cuenta con los atributos Id, Nombre, FechaNacimiento y Sexo. 
- **Procedimientos almacenados:** Para operaciones CRUD.  

- El script para la creación de la base de datos y los procedimientos, se encuentra dentro de la carpeta **Database**.

---

## Autor

**Nombre:** Natalia Moreno  
**Prueba:** Desarrollador .NET – Grupo Digital Bank  
