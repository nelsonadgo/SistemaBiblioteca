using System;
using System.Collections.Generic;
using System.Text;

namespace Colecciones
{
    internal class Lector
    {
        //Atributos
        private string nombre;
        private string apellido;
        private int DNI;
        private string titulo;
        private string autor;
        private string editorial;
        private int cantLibros;
        private bool libroPrestado;

        //Constructor
        public Lector(string nombre, string apellido, int DNI)
        {
            this.nombre = nombre;
            this.apellido = apellido;
            this.DNI = DNI;
        }
        
        //getters y setters
        public string getNombre()
        {
            return nombre;
        }
        public string getApellido()
        {
            return apellido;
        }
        public int getDNI()
        {
            return DNI;
        }

        //Metodos
        public override string ToString()
        {
            return $"Nombre: {nombre},\n DNI: {DNI}";
        }

        //Agregar libro a la lista de libros prestados
        public void AgregarLibro(Libro libro)
        {
            cantLibros++;
        }

        //Devolver libro
        public void DevolverLibro(Libro libro)
        {
            if (cantLibros > 0)
            {
                cantLibros--;
                libro = new Libro(titulo, autor, editorial);
                Console.WriteLine($"El libro '{libro.getTitulo()}' ha sido devuelto por {nombre}.");
            }
            else
            {
                Console.WriteLine("No tiene libros para devolver.");
            }
        }

        //Pedir Prestamo libro
        public bool Prestamo(Libro libro)
        {
            if (cantLibros > 3)
            {
                Console.WriteLine("No puede pedir prestado mas libros, ya tiene 3 libros en prestamo.");
                return false;
            }

            Console.WriteLine($"El libro '{libro.getTitulo()}' ha sido prestado a {nombre}.");
            cantLibros++;
            libroPrestado = true;
            return true;
            
        }

        public class Prestamos
        {
            private Lector lector;
            private Libro libro;

            public Prestamos(Lector lector, Libro libro)
            {
                this.lector = lector;
                this.libro = libro;
            }

            public Lector GetLector()
            {
                return lector;
            }

            public Libro GetLibro()
            {
                return libro;
            }
        }
    }
}
