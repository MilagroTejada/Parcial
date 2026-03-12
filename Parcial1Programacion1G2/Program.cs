using System;
using System.Collections.Generic;

namespace Parcial1Programacion1G2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("====================================");
            Console.WriteLine("   SISTEMA DE VEHICULOS - PARCIAL   ");
            Console.WriteLine("====================================\n");

            // Crear una lista de tipo Vehiculo
            List<Vehiculo> vehiculos = new List<Vehiculo>();

            // Crear objetos de clases hijas
            Carro carro1 = new Carro("Toyota", "Corolla", 2022, 4);
            Carro carro2 = new Carro("Honda", "Civic", 2023, 5);
            Moto moto1 = new Moto("Yamaha", "MT-07", 2021, 689);

            // Agregar los objetos a la lista
            vehiculos.Add(carro1);
            vehiculos.Add(carro2);
            vehiculos.Add(moto1);

            // Recorrer la lista usando foreach y llamar a los métodos
            foreach (var vehiculo in vehiculos)
            {
                vehiculo.MostrarInformacion();
                vehiculo.Encender();
                Console.WriteLine("------------------------------------");
            }

            Console.WriteLine("\nPrograma finalizado.");
            Console.WriteLine("Presiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}