using System;
using System.Text;

public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("=== CREACIÓN DE TRES PRODUCTOS ===");
        Producto cuaderno = new Producto("P001", "Cuaderno rayado", 45.00m, 30);
        Producto lapiz = new Producto("P002", "Lápiz HB", 12.50m, 100);
        Producto borrador = new Producto("P003", "Borrador blanco", 8.00m, 5);

        cuaderno.MostrarInformacion();
        lapiz.MostrarInformacion();
        borrador.MostrarInformacion();
        Console.WriteLine();

        Console.WriteLine("=== OPERACIONES VÁLIDAS ===");
        Ejecutar("Vender 10 cuadernos", () => cuaderno.Vender(10));
        Ejecutar("Reabastecer 20 borradores", () => borrador.Reabastecer(20));
        cuaderno.MostrarInformacion();
        borrador.MostrarInformacion();
        Console.WriteLine();

        Console.WriteLine("=== PRUEBAS CON CASOS INVÁLIDOS ===");
        Ejecutar("Crear producto con precio negativo (-20)",
            () => new Producto("P004", "Regla", -20.00m, 10));
        Ejecutar("Crear producto con nombre vacío",
            () => new Producto("P005", "", 15.00m, 10));
        Ejecutar("Vender 40 borradores cuando solo hay 25",
            () => borrador.Vender(40));
    }

    private static void Ejecutar(string descripcion, Action accion)
    {
        Console.WriteLine($"Prueba: {descripcion}");
        try
        {
            accion();
            Console.WriteLine("  Resultado: operación realizada correctamente.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"  Resultado: RECHAZADO -> {ex.Message}");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"  Resultado: RECHAZADO -> {ex.Message}");
        }
        Console.WriteLine();
    }
}
