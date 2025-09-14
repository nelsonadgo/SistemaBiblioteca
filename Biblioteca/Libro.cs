using System;
using System.Collections.Generic;
using System.Text;

namespace Colecciones
{
    internal class Libro
    {
        //Atributos
        private string titulo;
        private string autor;
        private string editorial;

        //Constructor
        public Libro(string titulo, string autor, string editorial)
        {
            this.titulo = titulo;
            this.autor = autor;
            this.editorial = editorial;
        }

        public string getTitulo()
        {
            return titulo;
        }

        public string getAutor()
        {
            return autor;
        }

        public string getEditorial()
        {
            return editorial;
        }

        public override string ToString()
        {
            return $"Titulo: {titulo},\n Autor: {autor},\n Editorial: {editorial}";
        }

        //Metodo
        public string Libros()
        {
            return $"Titulo: {titulo},\n Autor: {autor},\n Editorial: {editorial}";
        }
    }
}
