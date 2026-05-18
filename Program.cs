using System;

namespace EjercicioInterfaces
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Crear teléfono
            Telefono telefono1 = new Telefono()
            {
                Marca = "Samsung",
                Modelo = "Galaxy S23",
                EstaEncendido = false
            };

            // Crear laptop
            Laptop laptop1 = new Laptop()
            {
                Marca = "Dell",
                Modelo = "XPS 15",
                EstaEncendido = false,
                NivelBateria = 85
            };

            // Estado inicial
            Console.WriteLine("ESTADO INICIAL");
            Console.WriteLine("----------------------");

            telefono1.MostrarEstado();
            laptop1.MostrarEstado();

            // Encender dispositivos
            Console.WriteLine("ENCENDIENDO DISPOSITIVOS");
            Console.WriteLine("----------------------");

            telefono1.Encender();
            laptop1.Encender();

            Console.WriteLine();

            // Nuevo estado
            Console.WriteLine("NUEVO ESTADO");
            Console.WriteLine("----------------------");

            telefono1.MostrarEstado();
            laptop1.MostrarEstado();

            // Apagar dispositivos
            Console.WriteLine("APAGANDO DISPOSITIVOS");
            Console.WriteLine("----------------------");

            telefono1.Apagar();
            laptop1.Apagar();

            Console.WriteLine();

            // Estado final
            Console.WriteLine("ESTADO FINAL");
            Console.WriteLine("----------------------");

            telefono1.MostrarEstado();
            laptop1.MostrarEstado();

            Console.ReadKey();
        }
    }
}
