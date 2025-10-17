using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<string> colaClientes = new Queue<string>();
            int opcion = 0;

            do
            {
                Console.WriteLine("\nMenú del banco");
                Console.WriteLine("1.Registrar cliente"); // el programa lo agrega al final de la cola con enqueue
                Console.WriteLine("2.Atender cliente"); // se extrae al primer cliente con dequeue
                Console.WriteLine("3.Mostrar cola actual");
                Console.WriteLine("4.Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion) // es una estructura de selección múltiple el switch
                {
                    case 1: // cada opción posible del menú el case
                        Console.Write("Ingrese el nombre del cliente: ");
                        string nombre = Console.ReadLine();
                        colaClientes.Enqueue(nombre);
                        Console.WriteLine($"Cliente '{nombre}' registrado en la cola.");
                        break;

                    case 2:
                        if (colaClientes.Count > 0)
                        {
                            string atendido = colaClientes.Dequeue();
                            Console.WriteLine($"Se atendió al cliente: {atendido}");
                        }
                        else
                        {
                            Console.WriteLine("La cola está vacía, no hay clientes para atender.");
                        }
                        break;

                    case 3:
                        if (colaClientes.Count > 0)
                        {
                            Console.WriteLine("Clientes en espera:");
                            foreach (string c in colaClientes) // recorre todos los elementos de la colaClientes
                            {
                                Console.WriteLine($"- {c}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("La cola está vacía.");
                        }
                        break;

                    case 4:
                        Console.WriteLine("Saliendo del programa.");
                        break;

                    default:
                        Console.WriteLine("Opción inválida. Intente de nuevo.");
                        break;
                }

            } while (opcion != 4);
            //Como es menu interactivo, se usó el do-while para que se repita hasta que el usuario decida salir.
        }
    }
}
