using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrayss
{
    internal class Acciones
    {
        public void Agregar(List<double> lista)
        {
            Console.Write("Ingresa un número: ");
            if (double.TryParse(Console.ReadLine(), out double num))
            {
                lista.Add(num);
                Console.WriteLine("Número agregado.");
            }
            else
            {
                Console.WriteLine("Entrada inválida.");
            }
        }

        public void Mostrar(List<double> lista)
        {
            if (lista.Count == 0)
                Console.WriteLine("La lista está vacía.");
            else
                Console.WriteLine("Elementos: " + string.Join(", ", lista));
        }

        public void Suma(List<double> lista)
        {
            if (lista.Count == 0) Console.WriteLine("La lista está vacía.");
            else Console.WriteLine("Suma = " + lista.Sum());
        }

        public void Promedio(List<double> lista)
        {
            if (lista.Count == 0) Console.WriteLine("La lista está vacía.");
            else Console.WriteLine("Promedio = " + lista.Average());
        }

        public void Minimo(List<double> lista)
        {
            if (lista.Count == 0) Console.WriteLine("La lista está vacía.");
            else Console.WriteLine("Mínimo = " + lista.Min());
        }

        public void Maximo(List<double> lista)
        {
            if (lista.Count == 0) Console.WriteLine("La lista está vacía.");
            else Console.WriteLine("Máximo = " + lista.Max());
        }

        public void Primero(List<double> lista)
        {
            if (lista.Count == 0) Console.WriteLine("La lista está vacía.");
            else Console.WriteLine("Primer elemento = " + lista.First());
        }

        public void Ultimo(List<double> lista)
        {
            if (lista.Count == 0) Console.WriteLine("La lista está vacía.");
            else Console.WriteLine("Último elemento = " + lista.Last());
        }

        public void Ordenar(List<double> lista)
        {
            if (lista.Count == 0) Console.WriteLine("La lista está vacía.");
            else
            {
                lista.Sort();
                Console.WriteLine("Lista ordenada: " + string.Join(", ", lista));
            }
        }

        public void Reverso(List<double> lista)
        {
            if (lista.Count == 0) Console.WriteLine("La lista está vacía.");
            else
            {
                var invertida = new List<double>(lista);
                invertida.Reverse();
                Console.WriteLine("Lista al revés: " + string.Join(", ", invertida));
            }
        }

        public void NumeroElementos(List<double> lista)
        {
            Console.WriteLine("Número de elementos: " + lista.Count);
        }
    }
}