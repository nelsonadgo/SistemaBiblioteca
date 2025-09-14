using System;
using System.Collections.Generic;
using System.Text;

namespace Colecciones
{
    internal class Biblioteca
    {
        //Atributos
        private List<Libro> libros;
        private List<Lector> lectores;
        
        public Biblioteca()
        {
            this.libros = new List<Libro>();
            this.lectores = new List<Lector>();
        }

        public bool libroPrestado { get; private set; }

        //Metodos

        //Buscar un libro por su titulo
        private Libro BuscarLibro(string titulo)
        {
            Libro libroBuscado = null;
            int i = 0;
            while (i < libros.Count && !libros[i].getTitulo().Equals(titulo)) i++;
            if (i != libros.Count) libroBuscado = libros[i];
            return libroBuscado;
        }

        //Agregar un libro a la lista
        public bool AgregarLibro(string titulo, string autor, string editorial)
        {
            bool resultado = false;
            Libro libro;
            libro = BuscarLibro(titulo);
            if (libro == null)
            {
                libro = new Libro(titulo, autor, editorial);
                libros.Add(libro);
                resultado = true;
            }
            return resultado;
        }

        //Eliminar un libro
        public bool EliminarLibro(string titulo)
        {
            bool resultado = false;
            Libro libro;
            libro = BuscarLibro(titulo);
            if (libro != null)
            {
                libros.Remove(libro);
                resultado = true;
            }
            return resultado;
        }

        //Listar los libros
        public void ListarLibros()
        {
            foreach (var libro in libros)
            {
                Console.WriteLine(libro.ToString());
                Console.WriteLine("-------------------");
            }
        }

        //Alta de lector
        public bool AltaLector(string nombre, string apellido, int DNI)
        {
            bool resultado = false;
            Lector lector = BuscarLector(DNI);
            if (lector == null)
            {
                lector = new Lector(nombre,apellido, DNI);
                lectores.Add(lector);
                resultado = true;
            }
            return resultado;
        }

        //Prestar Libro
        public bool PrestarLibro(string titulo, int DNI)
        {
            bool prestado = false;
            Lector lector = BuscarLector(DNI);
            if (lector != null)
            {
                Libro libro = BuscarLibro(titulo);
                if (libro != null && !libroPrestado)
                {
                    // Asumiendo que el método Prestamo de Lector realiza el préstamo y retorna true si se realizó.
                    if (lector.Prestamo(libro))
                    {
                        libroPrestado = true;
                        prestado = true;

                        libroPrestado = libros.Remove(libro);
                    }
                }
            }
            return prestado;
        }

        //Recibir libro
        public string RecibirLibro(string titulo, string autor, string editorial)
        {
            Libro libro = BuscarLibro(titulo);
            if (libro != null && libroPrestado)
            {
                libroPrestado = false;
                return $"El libro '{titulo}' ha sido recibido correctamente.";
                //libro = new Libro(titulo, autor, editorial);
                //libros.Add(libro);
            }
            else if (libro == null)
            {
                return $"El libro '{titulo}' no existe en la biblioteca.";
            }
            else
            {
                return $"El libro '{titulo}' no estaba prestado.";
            }
        }

        //Buscar lector por Nombre
        public string BuscarLector(string nombre)
        {
            string lectorBuscado = null;
            int i = 0;
            while (i < lectores.Count && !lectores[i].getNombre().Equals(nombre)) i++;
            if (i != lectores.Count) lectorBuscado = lectores[i].ToString();
            return lectorBuscado;
        }

        //Buscar lector por DNI
        private Lector BuscarLector(int DNI)
        {
            Lector lectorBuscado = null;
            int i = 0;
            while (i < lectores.Count && lectores[i].getDNI() != DNI) i++;
            if (i != lectores.Count) lectorBuscado = lectores[i];
            return lectorBuscado;
        }


    }
}
