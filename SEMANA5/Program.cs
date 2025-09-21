using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SEMANA5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese el precio del producto: ");
            double precio = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("\nCodigos de descuento:");
            Console.WriteLine("1 = Estudiante (10% de descuento)");
            Console.WriteLine("2 = Empleado (15% de descuento)");
            Console.WriteLine("3 = Cliente frecuente (20% de descuento)");

            Console.Write("\nIngrese el codigo de descuento: ");
            int codigoD = Convert.ToInt32(Console.ReadLine());

            double descuento = 0;
            double descuentoA = 0;

            switch (codigoD)
            {
                case 1:
                    descuento = precio * 0.10;
                    break;
                case 2:
                    descuento = precio * 0.15;
                    break;
                case 3:
                    descuento = precio * 0.20;
                    break;
                default:
                    Console.WriteLine("Codigo de descuento no valido. No se aplicara descuento.");
                    descuento = 0;
                    break;
            }

            if (precio > 500)
            {
                descuentoA = precio * 0.05;
                Console.WriteLine("Descuento del 5% por compra mayor a 500");
            }

            double precioF = precio - descuento - descuentoA;

            Console.WriteLine("\n--- RESULTADO ---");
            Console.WriteLine("Precio original: "+precio);
            Console.WriteLine("Descuento aplicado: "+descuento);
            Console.WriteLine("Descuento adicional: "+descuentoA);
            Console.WriteLine("Precio final: "+precioF);

            Console.ReadKey();

        }
    }
}
