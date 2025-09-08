using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using static Arrayss.Program;

namespace Arrayss
{
    internal class Program
    {
        public enum menu
        {
            Agregar = 1,Mostrar,Suma,Promedio,Minimo,Maximo,Primero,Ultimo,Ordenar,Reverso,NumeroElementos,Salir
        }
            static void Main(string[] args)
        {
            List<double> numeros = new List<double>();
            Acciones acciones = new Acciones();
            bool continuar = true;

            while (continuar) 
            {
                Console.WriteLine("1) Agregar datos");
                Console.WriteLine("2) Mostrar todos los elementos");
                Console.WriteLine("3) Calcular suma");
                Console.WriteLine("4) Calcular promedio");
                Console.WriteLine("5) Obtener el valor mínimo");
                Console.WriteLine("6) Obtener el valor máximo");
                Console.WriteLine("7) Mostrar el primer elemento");
                Console.WriteLine("8) Mostrar el último elemento");
                Console.WriteLine("9) Ordenar el arreglo (menor a mayor)");
                Console.WriteLine("10) Mostrar el arreglo al revés");
                Console.WriteLine("11) Mostrar el número de elementos");
                Console.WriteLine("12) Salir");
                if (int.TryParse(Console.ReadLine(), out int opcion))
                {
                    menu opc = (menu)opcion;

                    switch (opc)
                    {
                    case menu.Agregar:
                        acciones.agregar();
                        break;
                    case menu.Mostrar:
                        acciones.mostrar();
                        break;
                    case menu.Suma:
                        Console.WriteLine($"Suma: {acciones.suma()}");
                        break;
                    case menu.Promedio:
                        Console.WriteLine($"Promedio: {acciones.promedio()}");
                        break;
                    case menu.Minimo:
                        Console.WriteLine($"Mínimo: {acciones.minimo()}");
                        break;
                    case menu.Maximo:
                        Console.WriteLine($"Máximo: {acciones.maximo()}");
                        break;
                    case menu.Primero:
                        Console.WriteLine($"Primero: {acciones.primero()}");
                        break;
                    case menu.Ultimo:
                        Console.WriteLine($"Último: {acciones.ultimo()}");
                        break;
                    case menu.Ordenar:
                        acciones.ordenar();
                        break;
                    case menu.Reverso:
                        acciones.reverso();
                        break;
                    case menu.NumeroElementos:
                        Console.WriteLine($"Número de elementos: {acciones.numeroelementos()}");
                        break;
                    case menu.Salir:
                        return;
                    default:
                        Console.WriteLine("Opción no válida");
                        break;
                }
            }
        }
    }
}
}
        

