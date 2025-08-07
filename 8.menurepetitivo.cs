using System;

public class ExplicacionGeneral
{

    public void MenuRepetitivo()
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("--- MENÚ DE OPCIONES ---");
            Console.WriteLine("1. Ver Saldo");
            Console.WriteLine("2. Depositar");
            Console.WriteLine("3. Salir");
            Console.WriteLine("------------------------");
            Console.Write("Selecciona una opción: ");

            if (int.TryParse(Console.ReadLine(), out opcion))
            {

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("\nOpción seleccionada: Ver Saldo. (Tu saldo es $100.00)");
                        break;
                    case 2:
                        Console.WriteLine("\nOpción seleccionada: Depositar. (Proceso de depósito iniciado...)");
                        break;
                    case 3:
                        Console.WriteLine("\nSaliendo del programa. ¡Hasta pronto!");
                        break;
                    default:
                        Console.WriteLine("\nOpción no válida. Por favor, elige una opción del 1 al 3.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("\nEntrada no válida. Por favor, ingresa un número.");
                opcion = 0; 
            }

            Console.WriteLine("\nPresiona cualquier tecla para continuar...");
            Console.ReadKey();

        } while (opcion != 3); 
    }
}

class Program
{
    static void Main(string[] args)
    {

        ExplicacionGeneral miClase = new ExplicacionGeneral();

        miClase.MenuRepetitivo();
    }