using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace DirectorioCmd
{
    public class MenuPrincipal : MenuBase
    {
        private readonly string _cadenaConexion;
        private readonly string _rutaArchivo;
        public MenuPrincipal(string cadenaConexion) : base("Mi Agenda Personal") 
        {
            _cadenaConexion = cadenaConexion;
            _rutaArchivo = "contactos.txt"; 
        }
        public MenuPrincipal(string cadenaConexion, string rutaArchivo) : base("Mi Agenda Personal")
        {
            _cadenaConexion = cadenaConexion;
            _rutaArchivo = rutaArchivo;
            //_rutaArchivo = "Archivos/contactos.txt";
        }

        public override void DesplegarOpciones()
        {
            MostrarEncabezado();

            Console.WriteLine("1) Directorio");
            Console.WriteLine("2) Eventos");
            Console.WriteLine("--------------------------------");
            Console.WriteLine("0) Salir de la Agenda");
        }

        public override bool EjecutarOpcion(int opcion)
        {
            switch (opcion)
            {
                case 0:
                    Console.WriteLine("Saliendo de la Agenda");
                    return false;
                case 1:
                    
                    CapaLogica.Agenda.Directorio.ContactoServicio contactoServicio = new CapaLogica.Agenda.Directorio.ContactoServicio(_cadenaConexion, _rutaArchivo);
                    
                    IMenu menuDirectorio = new MenuDirectorio(contactoServicio);
                    bool enDirectorio = true;
                    while (enDirectorio)
                    {
                        menuDirectorio.DesplegarOpciones();
                        int opcionDirectorio = menuDirectorio.LeerOpcion();
                        enDirectorio = menuDirectorio.EjecutarOpcion(opcionDirectorio);
                    }
                    return true;
                case 2:
                    Console.WriteLine("\n[ Módulo de Eventos en construcción... ]");
                    Console.WriteLine("Presione cualquier tecla para continuar...");
                    Console.ReadKey();
                    return true;

                default:
                    Console.WriteLine("\nOpción inválida.");
                    Console.WriteLine("Presione cualquier tecla para continuar...");
                    Console.ReadKey();
                    return true;

            }
        }        
        
    }
}
