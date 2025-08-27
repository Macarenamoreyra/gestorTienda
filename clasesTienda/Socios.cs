using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clasesbiblioteca
{
    public class Socio
    {
        public string Nombre { get; set; }
        public int teléfono { get; set; }
        public Socio(string nombre, int teléfono)
        {
            Nombre = nombre;
        }
    }

}
