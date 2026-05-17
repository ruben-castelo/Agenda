using CapaEntidades.Agenda.Directorio;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Security.AccessControl;
using System.Text;

namespace CapaDatos.Agenda.Directorio
{
    public class ContactoRepositorio
    {
        #region Atributos
        private static List<Contacto> _listaContactos = new List<Contacto>();
        private static int _siguienteID = 1;
        private readonly string _conexionBaseDatos;
        private readonly string _rutaArchivo = "contactos.txt";
        #endregion

        #region Propiedades

        #endregion

        #region Constructores
        public ContactoRepositorio(string cadenaConexion)
        {
            _conexionBaseDatos = cadenaConexion;
        }
        public ContactoRepositorio(string cadenaConexion, string rutaArchivo)
        {
            _conexionBaseDatos = cadenaConexion;
            _rutaArchivo = rutaArchivo;
        }
        #endregion

        #region Metodos Publicos
        public int Crear(Contacto nuevoContacto)
        {
            nuevoContacto.ID = _siguienteID;
            _siguienteID++;
            _listaContactos.Add(nuevoContacto);

            return nuevoContacto.ID;
        }

        public List<Contacto> ObtenerTodos()
        {
            return _listaContactos;
        }

        public Contacto ObtenerPorID(int id)
        {
            return _listaContactos.FirstOrDefault(c => c.ID == id);
        }

        public List<Contacto> ObtenerPorNombre(string busqueda)
        {
            return _listaContactos.Where(c => c.Nombre.Contains(busqueda, StringComparison.OrdinalIgnoreCase) || c.Apellidos.Contains(busqueda, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public bool Actualizar(Contacto contactoModificado)
        {
            Contacto contactoExistente = ObtenerPorID(contactoModificado.ID);

            if (contactoExistente != null)
            {
                contactoExistente.Nombre = contactoModificado.Nombre;
                contactoExistente.Apellidos = contactoModificado.Apellidos;
                contactoExistente.Telefono = contactoModificado.Telefono;
                return true;
            }
            return false;
        }

        public bool Eliminar(int id)
        {
            Contacto contactoExistente = ObtenerPorID(id);
            if (contactoExistente != null)
            {
                _listaContactos.Remove(contactoExistente);
                return true;
            }
            return false;
        }

        public void EscribirArchivo()
        {
            string carpetaDestino  = Path.GetDirectoryName(_rutaArchivo)?? "contactos.txt";
            if(!string.IsNullOrEmpty(carpetaDestino) && !Directory.Exists(carpetaDestino))
            {
                Directory.CreateDirectory(carpetaDestino);
            }

            List<string> registros = new List<string>();
            foreach (var contacto in _listaContactos)
            {
                string registro = $"{contacto.ID}|{contacto.Nombre}|{contacto.Apellidos}|{contacto.Telefono}";
                registros.Add(registro);
            }

            File.WriteAllLines(_rutaArchivo, registros, Encoding.UTF8);
        }

        public void LeerArchivo()
        {
            if (!File.Exists(_rutaArchivo))
                return;

            string[] registros = File.ReadAllLines(_rutaArchivo);
            _listaContactos.Clear();

            int IdMaximo = 0;
            foreach(string registro in registros)
            {
                try
                {
                    string[] datos = registro.Split('|');
                    if (datos.Length == 4)
                    {
                        var contacto = new Contacto()
                        {
                            ID = int.Parse(datos[0]),
                            Nombre = datos[1],
                            Apellidos = datos[2],
                            Telefono = datos[3]
                        };
                        _listaContactos.Add(contacto);

                        if (contacto.ID > IdMaximo)
                            IdMaximo = contacto.ID;
                    }
                }
                catch
                {
                    continue;
                }
                
            }

            _siguienteID = IdMaximo + 1;                    
        }

        #endregion

        #region Metodos Privados

        #endregion
    }
}
