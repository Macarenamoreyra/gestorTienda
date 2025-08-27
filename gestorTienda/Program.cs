static Gestiondebiblioteca biblioteca = new();

static void Main()
{
    List<Libro> libros = new List<Libro>();

    while (true)
    {
        Console.WriteLine("\n--- Menú Biblioteca ---" ); 
        Console.WriteLine("1. registrar libro"); //muestra opciones al usuario
        Console.WriteLine("2. registrar préstamo");
        Console.WriteLine("3. verr información de un libro");
        Console.WriteLine("4. ver todos los libros");
        Console.WriteLine("5. salir");

        string opcion = Console.ReadLine();

        if (opcion == "1")
        {
            Console.Write("físico o digital: ");
            string tipo = Console.ReadLine();

            Console.Write("Título: ");
            string titulo = Console.ReadLine();

            Console.Write("Autor: ");
            string autor = Console.ReadLine();

            string isbn;
            while (true)
            {
                Console.Write("ISBN: ");
                isbn = Console.ReadLine();
                if (libros isbn == isbn)) //si el libro que quiere registrar ya tiene ese identificador envía mensaje de error
                    Console.WriteLine("Ya existe un libro con ese isbn. ntente otro.");
                else break;
            }

            Libro nuevo = new Libro(); // registra libro y lo agrega a una lista
            this.Titulo = titulo; //pide al usuario el registro de los datos del libro
            this.Autor = autor;
            this.ISBN = isbn;
            this.Tipo = tipo;

            libros.Add(libros); //Agrega el libro recién creado a la lista de libros(libros).

            Console.WriteLine("Libro registrado.");
        }
        else if (opcion == "2")
        {
            Console.Write("ISBN del libro: ");
            string isbn = Console.ReadLine(); // pide al usuario que ingrese una clave

            foreach (Libro l in libros) // recorre la lista libros 
            {
                if (l.ISBN == isbn) 
                {
                    libro = l;
                    break;
                }
            }

            if (libro == null)
            {
                Console.WriteLine("No se encontró el libro.");
            }
            
            else
            {
                Console.Write("Nombre del socio: "); // si lo encuentra pide los datos al socio para ejecutar el registro
                string nombre = Console.ReadLine();
                Console.Write("Duración del préstamo (días): ");
                int dias = int.Parse(Console.ReadLine()); // si el valor ingresado por el usuario es valido entonces lo deja continuar

                Socios socios = new Socios(nombre); //registra un nuevo socio
                Prestamos prestamo = new Prestamos(socio, DateTime, dias); // registra el prestamo 

                libro.Prestamos.Add(prestamo); 
                libro.CantidadPrestamos++; 

                if (libro.Tipo == "Fisico") libro.Prestado = true; //una vez realizado el prestamo el libro queda registrado como prestado

                Console.WriteLine("libro prestado");
            }
        }
        else if (opcion == "3")
        {
            Console.Write("ISBN del libro: ");
            string isbn = Console.ReadLine();

            if (isbn == null) // si el identificador del libro es nulo entonces manda mensaje de error
            {
                Console.WriteLine("No se encontró el libro.");
            }
            else // sino, muestra los datos del libro solicitado por el usuario
            {
                Console.WriteLine($"Título: {libro.Titulo}");
                Console.WriteLine($"Autor: {libro.Autor}");
                Console.WriteLine($"Tipo: {libro.Tipo}")
            }
        }
        else if (opcion == "4")
       
        else if (opcion == "5")
        {
            break;
        }
        else
        {
            Console.WriteLine("Opción inválida.");
        }
    }

}
}
