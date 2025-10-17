using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<int> pila = new Stack<int>();
            int opcion = 0;

            do //do while para permitir al usuario realizar varias operaciones hasta que elija la opción de salir.
            {
                Console.WriteLine("\nMenú de pila");
                Console.WriteLine("1.Insertar"); //Usando Push
                Console.WriteLine("2.Eliminar"); //Usando Pop
                Console.WriteLine("3.Mostrar pila");
                Console.WriteLine("4.Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion) //es una estructura de selección múltiple el switch
                {
                    case 1: //cada opción posible del menú los case
                        Console.Write("Ingrese un número entero: ");
                        int numero = int.Parse(Console.ReadLine());
                        pila.Push(numero);
                        Console.WriteLine($"Se insertó el número {numero} en la pila.");
                        break;

                    case 2:
                        if (pila.Count > 0)
                        {
                            int eliminado = pila.Pop();
                            Console.WriteLine($"Se eliminó el número {eliminado} de la pila.");
                        }
                        else
                        {
                            Console.WriteLine("La pila está vacía, no se puede eliminar.");
                        }
                        break;

                    case 3:
                        if (pila.Count > 0)
                        {
                            Console.WriteLine("Contenido actual de la pila:");
                            foreach (int n in pila) //recorre cada elemento y se muestran del más reciente al más antiguo
                            {
                                Console.WriteLine(n);
                            }
                        }
                        else
                        {
                            Console.WriteLine("La pila está vacía.");
                        }
                        break;

                    case 4:
                        Console.WriteLine("Saliendo del programa");
                        break;

                    default:
                        Console.WriteLine("Opción inválida. Intente de nuevo.");
                        break;
                }

            } while (opcion != 4);
        }
    }
}
