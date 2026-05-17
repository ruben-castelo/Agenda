using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DirectorioCmd
{
    public abstract class MenuBase : IMenu
    {
        protected string TituloMenu {  get; set; }
        protected MenuBase(string titulo)
        {
            TituloMenu = titulo;
        }

        public abstract void DesplegarOpciones();

        public virtual int LeerOpcion()
        {
            string entrada;
            int opcion;
            bool esOpcionValida;

            Console.Write("\n Seleccione opción: ");
            entrada = Console.ReadLine() ?? "";
            esOpcionValida = int.TryParse(entrada, out opcion);

            return esOpcionValida ? opcion : -1;
        }

        public abstract bool EjecutarOpcion(int opcion);

        protected void MostrarEncabezado()
        {
            Console.Clear();
            Console.WriteLine("================================");
            Console.WriteLine($"    {TituloMenu.ToUpper()}    ");
            Console.WriteLine("================================");
        }
    }
}
