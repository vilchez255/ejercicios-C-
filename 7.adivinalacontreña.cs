using System;

public class ExplicacionGeneral
{

    public void AdivinaLaContrasena()
    {
        string contrasenaCorrecta = "secreto123";
        string contrasenaIngresada = "";

        while (contrasenaIngresada != contrasenaCorrecta)
        {
            Console.Write("Ingresa la contraseña: ");
            contrasenaIngresada = Console.ReadLine();

            if (contrasenaIngresada != contrasenaCorrecta)
            {
                Console.WriteLine("Contraseña incorrecta. Inténtalo de nuevo.");
            }
        }

        Console.WriteLine("¡Acceso concedido!");
    }
}

class Program
{
    static void Main(string[] args)
    {

        ExplicacionGeneral miClase = new ExplicacionGeneral();

        miClase.AdivinaLaContrasena();

    }
}