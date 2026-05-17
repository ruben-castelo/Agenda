using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using Microsoft.Extensions.Configuration;

namespace DirectorioCmd
{
    internal class Program
    {
        private static string _cadenaConexion = "";
        private static string _rutaArchivo = "";
        static void Main(string[] args)
        {
            _cadenaConexion = ObtenerConfiguracion();
            _rutaArchivo = ObtenerRuta();

            MostrarMenu(_cadenaConexion,_rutaArchivo);
        }

        private static void MostrarMenu(string cadenaConexion, string rutaArchivo)
        {
            IMenu menuPrincipal = new MenuPrincipal(cadenaConexion,rutaArchivo);
            bool enEjecucion = true;

            while (enEjecucion)
            {
                menuPrincipal.DesplegarOpciones();
                int opcion = menuPrincipal.LeerOpcion();
                enEjecucion = menuPrincipal.EjecutarOpcion(opcion);
            }
        }
        
        static void MuestraSubMenu(IMenu subMenu)
        {
            bool volver = false;
            while (!volver)
            {
                subMenu.DesplegarOpciones();
                int opcion = subMenu.LeerOpcion();
                volver = subMenu.EjecutarOpcion(opcion);
            }
        }
        static void EsperarRespuesta()
        {
            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
        }
        private static string ObtenerConfiguracion()
        {
            IConfigurationBuilder builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            return builder.Build().GetConnectionString("AgendaBD") ?? "";
        }

        private static string ObtenerRuta()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            return builder.Build().GetSection("Rutas")["ArchivoContactos"] ?? "contactos.txt";
        }
    }
}
