using CapaEntidades.Agenda.Directorio;
using System;
using System.Collections.Generic;
using System.Text;
using Repositorio = CapaDatos.Agenda.Directorio;

namespace CapaLogica.Agenda.Directorio
{
    public class ContactoServicio
    {
        #region Atributos (Variables internas)
        private readonly Repositorio.ContactoRepositorio _repositorio;        
        #endregion

        #region Propiedades

        #endregion

        #region Constructores
        public ContactoServicio(string cadenaConexion)
        {
            _repositorio = new Repositorio.ContactoRepositorio(cadenaConexion);
        }
        public ContactoServicio(string cadenaConexion, string rutaArchivo)
        {
            _repositorio = new Repositorio.ContactoRepositorio(cadenaConexion, rutaArchivo);            
        }
        #endregion

        #region Metodos Públicos

        public int CrearContacto(Contacto nuevo)
        {
            Validar(nuevo);
            return _repositorio.Crear(nuevo);            
        }

        public void ActualizarContacto(Contacto modificado)
        {
            Validar(modificado);
            bool seGuardo = _repositorio.Actualizar(modificado);
            if (!seGuardo)
                throw new Exception($"Error: No se encontró contracto [{modificado.ID}] {modificado.Nombre}");
        }

        public List<Contacto> MostrarTodos()
        {
            return _repositorio.ObtenerTodos();
        }

        public List<Contacto> BuscarPorNombre(string busqueda)
        {
            if (string.IsNullOrWhiteSpace(busqueda))
                throw new ArgumentException("Error: Debe ingresar texto para buscar");

            return _repositorio.ObtenerPorNombre(busqueda);
        }

        public Contacto BuscarPorID(int id)
        {
            if (id <= 0) 
                throw new ArgumentException("Error: El ID debe ser mayor a cero");

            return _repositorio.ObtenerPorID(id);
        }

        public void EliminarContacto(int id)
        {
            bool seElimino = _repositorio.Eliminar(id);
            if(!seElimino)
                throw new Exception("Error: No se encontró contacto con el ID: " + id);
        }


        public void EscribirArchivo()
        {
            _repositorio.EscribirArchivo();
        }

        public void LeerArchivo()
        {
            _repositorio.LeerArchivo();
        }
        #endregion

        #region Metodos Privados
        private void Validar(Contacto contacto)
        {
            if (string.IsNullOrWhiteSpace(contacto.Nombre))
                throw new ArgumentException("Error: El nombre del contacto no puede estar vacio.");
            if (string.IsNullOrWhiteSpace(contacto.Apellidos))
                throw new ArgumentException("Error: El apellido no puede estar vacío");
            if (!string.IsNullOrWhiteSpace(contacto.Telefono))
            {
                if (contacto.Telefono.Length < 10)
                    throw new ArgumentException("El teléfono debe ser de 10 digitos");
                if (!contacto.Telefono.All(char.IsDigit))
                    throw new ArgumentException("El telefono solo debe contener números (sin espacios ni guiones)");

            }

        }
        #endregion
    }
}
