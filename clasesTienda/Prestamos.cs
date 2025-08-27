using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clasesbiblioteca
{
    public class Prestamos
    {
        public Socio Socios { get; set; }
        public DateTime Fecha { get; set; }
        public int DuracionDias { get; set; }

        public Prestamos(Socio socio, DateTime fecha, int duracionDias)
        {
            this.Socios = socio;
            this.Fecha = fecha;
            this.DuracionDias = duracionDias;
        }
    }

}

