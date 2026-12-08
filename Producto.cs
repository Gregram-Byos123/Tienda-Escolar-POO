using System;
using System.Globalization;

public class Producto
{
    private readonly string _codigo;
    private string _nombre;
    private decimal _precio;
    private int _existencia;

    public Producto(string codigo, string nombre, decimal precio, int existencia)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            throw new ArgumentException("El código no puede estar vacío.");
        }

        _codigo = codigo.Trim();
        Nombre = nombre;
        Precio = precio;
        Existencia = existencia;
    }

    public string Codigo
    {
        get { return _codigo; }
    }

    public string Nombre
    {
        get { return _nombre; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("El nombre no puede quedar vacío.");
            }
            _nombre = value.Trim();
        }
    }

    public decimal Precio
    {
        get { return _precio; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("El precio debe ser mayor que cero.");
            }
            _precio = value;
        }
    }

    public int Existencia
    {
        get { return _existencia; }
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("La existencia no puede ser negativa.");
            }
            _existencia = value;
        }
    }

    public void Vender(int cantidad)
    {
        if (cantidad <= 0)
        {
            throw new ArgumentException("La cantidad a vender debe ser mayor que cero.");
        }

        if (cantidad > _existencia)
        {
            throw new InvalidOperationException(
                $"No hay suficiente existencia. Disponible: {_existencia}, solicitado: {cantidad}.");
        }

        _existencia -= cantidad;
    }

    public void Reabastecer(int cantidad)
    {
        if (cantidad <= 0)
        {
            throw new ArgumentException("La cantidad a reabastecer debe ser mayor que cero.");
        }

        _existencia += cantidad;
    }

    public void MostrarInformacion()
    {
        Console.WriteLine($"Código:     {_codigo}");
        Console.WriteLine($"Nombre:     {_nombre}");
        Console.WriteLine($"Precio:     RD$ {_precio.ToString("N2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Existencia: {_existencia} unidades");
        Console.WriteLine("------------------------------");
    }
}
