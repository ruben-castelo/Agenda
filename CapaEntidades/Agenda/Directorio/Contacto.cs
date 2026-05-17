using System;
using System.Collections.Generic;
using System.Text;

namespace CapaEntidades.Agenda.Directorio
{
    public class Contacto
    {
        private string _correo = string.Empty;

        public int ID { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public override string ToString()
        {
            return $"[{ID}] {Nombre} {Apellidos} - Tel: {Telefono}";
        }
    }
  
}
