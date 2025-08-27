using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using clasesTienda;

namespace clasesTienda
{
    class Libro
    {
        public string Titulo; // titulo del libro
        public string Autor; //nombre autor
        public string ISBN; // codigo identificador del libro
        public string tipo; //Pregunta si el libro es "Fisico" o "Digital"
        public bool Prestado = true;
        public int CantidadPrestamos = 0;

        public List<Prestamos> Prestamos = new List<Prestamos>(); // se guarda en una lista prestamos cada vez que el libro es prestado con sus respectivos datos
        public bool EstaDisponible()  //Esta función devuelve un valor booleano true o false, según el tipo de libro y si está prestado o no

        {
            if (tipo == "Digital") return true // si el libro es digital se encuentra disponible 
            return !Prestado; // por lo tanto no se encuentra prestado
        }
    }


    

}
  

