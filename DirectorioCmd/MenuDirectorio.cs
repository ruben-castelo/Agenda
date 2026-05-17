using CapaEntidades.Agenda.Directorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace DirectorioCmd
{
    public class MenuDirectorio : MenuBase
    {
        CapaLogica.Agenda.Directorio.ContactoServicio _servicio;
        public MenuDirectorio(CapaLogica.Agenda.Directorio.ContactoServicio servicio) : base("Directorio Telefónico") 
        {
            _servicio = servicio;
            LeerDesdeArchivo();
        }
        public override void DesplegarOpciones()
        {
            MostrarEncabezado();

            Console.WriteLine("1) Agregar Contacto");
            Console.WriteLine("2) Mostrar Todos los Contactos");
            Console.WriteLine("3) Buscar Contacto");
            Console.WriteLine("4) Editar Contacto");
            Console.WriteLine("5) Eliminar Contacto");
            Console.WriteLine("--------------------------------");
            Console.WriteLine("0) Volver al Menú Principal");
        }

        public override bool EjecutarOpcion(int opcion)
        {
            switch(opcion)
            {
                case 0:
                    EscribirArchivo();
                    return false;
                case 1:
                    CrearContacto();
                    break;
                case 2:
                    MostrarTodos();
                    break;
                case 3:
                    BuscarContacto();
                    break;
                case 4:
                    EditarContacto();
                    break;
                case 5:
                    EliminarContacto();                    
                    break;
                default:
                    Console.WriteLine("Opción inválida");
                    break;
            }

            if (opcion !=  0)
            {
                Console.WriteLine("Presione cualquier tecla para continuar ...");
                Console.ReadKey();
            }

            return true;
        }

        public void CrearContacto()
        {
            Console.Clear();
            Console.WriteLine("=== NUEVO CONTACTO ===");

            CapaEntidades.Agenda.Directorio.Contacto nuevoContacto = new CapaEntidades.Agenda.Directorio.Contacto();
            
            Console.Write("Nombre: ");
            nuevoContacto.Nombre = Console.ReadLine();

            Console.Write("Apellidos: ");
            nuevoContacto.Apellidos = Console.ReadLine();
            
            Console.Write("Telefono: ");
            nuevoContacto.Telefono = Console.ReadLine();

            try
            {
                int nuevoID = _servicio.CrearContacto(nuevoContacto);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Se guardó con éxito al contacto {nuevoContacto.Nombre} con el ID: {nuevoID}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor= ConsoleColor.Red;
                Console.WriteLine(ex.Message);
                Console.ResetColor();
            }
        }

        public void MostrarTodos()
        {
            Console.Clear();
            Console.WriteLine("=== LISTA DE CONTACTOS ===");

            List<Contacto> listaContactos = _servicio.MostrarTodos();
            Console.WriteLine();
            if (listaContactos.Count > 0)
            {
                
                foreach (Contacto contacto in listaContactos)
                {
                    Console.WriteLine(contacto.ToString());
                }
                
            }
            else
                Console.WriteLine("No hay contactos registrados.");

            Console.WriteLine();
        }

        public void BuscarContacto()
        {
            Console.Clear();
            Console.WriteLine("=== BUSCAR CONTACTO ===");

            Console.Write("Ingrese el nombre a buscar: ");
            string busqueda = Console.ReadLine() ?? "";

            try
            {
                // Asumiendo que tu método en el servicio se llama BuscarPorNombre
                List<Contacto> resultados = _servicio.BuscarPorNombre(busqueda);

                Console.WriteLine();
                if (resultados.Count > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"Se encontraron {resultados.Count} coincidencias:");
                    Console.ResetColor();

                    foreach (var contacto in resultados)
                    {
                        Console.WriteLine(contacto.ToString());
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("No se encontraron contactos que coincidan con la búsqueda.");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
                Console.ResetColor();
            }
        }

        public void EditarContacto()
        {
            Console.Clear();
            Console.WriteLine("=== EDITAR CONTACTO ===");

            Console.Write("Ingrese el ID del contacto que desea editar: ");
            if (int.TryParse(Console.ReadLine(), out int idEditar))
            {
                // Opcional: Podrías buscar el contacto primero para mostrar sus datos actuales
                // Pero para mantenerlo simple, pedimos los nuevos datos directamente
                Console.WriteLine("\nIngrese los nuevos datos (deje en blanco para mantener el actual - requiere lógica extra, o escriba los nuevos):");

                Contacto contactoModificado = new Contacto();
                contactoModificado.ID = idEditar; // Es vital asignar el ID para que la base de datos sepa a quién actualizar

                Console.Write("Nuevo Nombre: ");
                contactoModificado.Nombre = Console.ReadLine();

                Console.Write("Nuevos Apellidos: ");
                contactoModificado.Apellidos = Console.ReadLine();

                Console.Write("Nuevo Teléfono: ");
                contactoModificado.Telefono = Console.ReadLine();

                try
                {
                    _servicio.ActualizarContacto(contactoModificado);

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\n¡Contacto actualizado correctamente!");
                    Console.ResetColor();
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\nError al editar: {ex.Message}");
                    Console.ResetColor();
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("El ID ingresado no es un número válido.");
                Console.ResetColor();
            }
        }

        public void EliminarContacto()
        {
            Console.Clear();
            Console.WriteLine("=== ELIMINAR CONTACTO ===");

            Console.Write("Ingrese el ID del contacto que desea eliminar: ");
            if (int.TryParse(Console.ReadLine(), out int idEliminar))
            {
                // Confirmación de seguridad
                Console.Write($"¿Está seguro que desea eliminar el ID {idEliminar}? (S/N): ");
                string confirmacion = Console.ReadLine()?.ToUpper() ?? "";

                if (confirmacion == "S")
                {
                    try
                    {
                        _servicio.EliminarContacto(idEliminar);

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\n¡Contacto eliminado exitosamente!");
                        Console.ResetColor();
                    }
                    catch (Exception ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"\nError al eliminar: {ex.Message}");
                        Console.ResetColor();
                    }
                }
                else
                {
                    Console.WriteLine("\nOperación cancelada.");
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("El ID ingresado no es un número válido.");
                Console.ResetColor();
            }
        }

        private void LeerDesdeArchivo()
        {
            try
            {
                _servicio.LeerArchivo();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("[AVISO] Hubo problemas al cargar los contactos.");
                Console.WriteLine("Causa: " + ex.Message);
                Console.WriteLine("La Agenda iniciará, pero puede estar incompleta. ");
                Console.ResetColor();
                Console.ReadKey();
            }            
        }

        private void EscribirArchivo()
        {
            try
            {
                _servicio.EscribirArchivo();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[ERROR] Hubo problemas al guardar los contactos.");
                Console.WriteLine("Causa: " + ex.Message);
                Console.ResetColor();
                Console.ReadKey();
            }
        }
    }
}
