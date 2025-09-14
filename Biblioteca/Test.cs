using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
namespace Colecciones
{
    internal class Test
    {
        static void Main(string[] args)
        {
            Biblioteca biblioteca = new Biblioteca();
            CargarLibros(10);
            CargarLibros(2);
            biblioteca.ListarLibros();
            biblioteca.EliminarLibro("Libro 5");
            biblioteca.ListarLibros();
            void CargarLibros(int cantidad)
            {
                bool pude;
                for (int i = 1; i <= cantidad; i++)
                {
                    pude = biblioteca.AgregarLibro($"Libro {i}", $"Autor {i}", $"Editorial {i}");
                    if (pude)
                    {
                        Console.WriteLine($"Se agrego el libro: Libro {i}");
                    }
                    else
                    {
                        Console.WriteLine($"No se pudo agregar el libro: Libro {i} porque ya existe.");
                    }
                }
            }

            //Agregar lectores y prestar libros
            Lector lector1 = new Lector("Juan ", "Perez ", 12345678);
            Lector lector2 = new Lector("Maria ", "Gomez ", 87654321);
            Libro libro1 = new Libro("Cien Años de Soledad", "Gabriel Garcia Marquez", "Sudamericana");
            Libro libro2 = new Libro("Don Quijote de la Mancha", "Miguel de Cervantes", "Francisco de Robles");
            Libro libro3 = new Libro("La Sombra del Viento", "Carlos Ruiz Zafón", "Planeta");
            Libro libro4 = new Libro("1984", "George Orwell", "Secker & Warburg");
            lector1.AgregarLibro(libro1);
            lector1.AgregarLibro(libro2);
            lector1.AgregarLibro(libro3);
            lector1.AgregarLibro(libro4);
            lector1.DevolverLibro(libro2);
            lector1.Prestamo(libro1);
            //lector1.Prestamo(libro2);
            lector1.Prestamo(libro3);
            lector1.Prestamo(libro4);
            lector2.Prestamo(libro2);

            



        }
    }
}
