using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DirectorioCmd
{
    public interface IMenu
    {
        void DesplegarOpciones();
        int LeerOpcion();
        bool EjecutarOpcion(int opcion);
    }
}
