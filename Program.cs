using System;
using System.Collections.Generic;
using System.Linq;

// 1. Principio de Responsabilidad Única (SRP)

// La clase Producto tiene la única responsabilidad de representar un producto.
public class Producto
{
    public string Nombre { get; set; }
    public decimal Precio { get; set; }

    public Producto(string nombre, decimal precio)
    {
        Nombre = nombre;
        Precio = precio;
    }
}

// La clase Cliente tiene la única responsabilidad de representar a un cliente.
public class Cliente
{
    public string Nombre { get; set; }
    public string Email { get; set; }

    public Cliente(string nombre, string email)
    {
        Nombre = nombre;
        Email = email;
    }
}

// La clase Orden tiene la única responsabilidad de gestionar los ítems de una orden.
public class Orden
{
    public Cliente Cliente { get; set; }
    public List<Tuple<Producto, int>> Items { get; private set; } = new List<Tuple<Producto, int>>();

    public Orden(Cliente cliente)
    {
        Cliente = cliente;
    }

    public void AgregarItem(Producto producto, int cantidad)
    {
        Items.Add(Tuple.Create(producto, cantidad));
    }

    public decimal CalcularTotal()
    {
        return Items.Sum(item => item.Item1.Precio * item.Item2);
    }
}

// La interfaz IProcesadorPagos define la responsabilidad de procesar pagos.
public interface IProcesadorPagos
{
    void ProcesarPago(Orden orden, decimal monto);
}

// La clase ProcesadorPagosTarjetaCredito implementa la lógica específica para procesar pagos con tarjeta de crédito.
public class ProcesadorPagosTarjetaCredito : IProcesadorPagos
{
    public void ProcesarPago(Orden orden, decimal monto)
    {
        // Simulación de la lógica de procesamiento con tarjeta de crédito
        Console.WriteLine($"[Tarjeta de Crédito] Procesando pago de ${monto:F2} para la orden del cliente {orden.Cliente.Nombre}.");
        Console.WriteLine($"[Tarjeta de Crédito] Pago exitoso.");
    }
}

// La clase ProcesadorPagosPaypal implementa la lógica específica para procesar pagos con PayPal.
public class ProcesadorPagosPaypal : IProcesadorPagos
{
    public void ProcesarPago(Orden orden, decimal monto)
    {
        // Simulación de la lógica de procesamiento con PayPal
        Console.WriteLine($"[PayPal] Redirigiendo a PayPal para el pago de ${monto:F2} para la orden del cliente {orden.Cliente.Nombre}.");
        Console.WriteLine($"[PayPal] Pago completado.");
    }
}

// La interfaz IGeneradorFacturas define la responsabilidad de generar facturas.
public interface IGeneradorFacturas
{
    void GenerarFactura(Orden orden);
}

// La clase GeneradorFacturasPDF implementa la lógica específica para generar facturas en formato PDF.
public class GeneradorFacturasPDF : IGeneradorFacturas
{
    public void GenerarFactura(Orden orden)
    {
        Console.WriteLine($"[Factura PDF] Generando factura para la orden del cliente {orden.Cliente.Nombre}. Total: ${orden.CalcularTotal():F2}");
        foreach (var item in orden.Items)
        {
            Console.WriteLine($"[Factura PDF] - {item.Item1.Nombre} x {item.Item2} = ${item.Item1.Precio * item.Item2:F2}");
        }
        Console.WriteLine($"[Factura PDF] Factura generada y guardada como 'factura_{orden.Cliente.Nombre.Replace(' ', '_')}.pdf'.");
    }
}

// La clase GeneradorFacturasEmail implementa la lógica específica para enviar facturas por correo electrónico.
public class GeneradorFacturasEmail : IGeneradorFacturas
{
    public void GenerarFactura(Orden orden)
    {
        Console.WriteLine($"[Factura Email] Enviando factura por correo electrónico a {orden.Cliente.Email} para la orden. Total: ${orden.CalcularTotal():F2}");
        // Simulación de envío de correo electrónico
        Console.WriteLine($"[Factura Email] Asunto: Factura de su compra.");
        Console.WriteLine($"[Factura Email] Cuerpo del correo: Adjuntamos su factura en formato PDF.");
        Console.WriteLine($"[Factura Email] Correo electrónico enviado con éxito.");
    }
}

// La clase ServicioOrdenes tiene la responsabilidad de gestionar el flujo de las órdenes.
public class ServicioOrdenes
{
    private readonly IProcesadorPagos _procesadorPagos;
    private readonly IGeneradorFacturas _generadorFacturas;

    // 4. Principio de Inversión de Dependencias (DIP)
    // El ServicioOrdenes depende de abstracciones (interfaces) para el procesamiento de pagos y la generación de facturas,
    // en lugar de depender directamente de implementaciones concretas.
    public ServicioOrdenes(IProcesadorPagos procesadorPagos, IGeneradorFacturas generadorFacturas)
    {
        _procesadorPagos = procesadorPagos;
        _generadorFacturas = generadorFacturas;
    }

    public void ProcesarOrden(Orden orden)
    {
        decimal total = orden.CalcularTotal();

        // Realizar el pago utilizando el procesador de pagos inyectado.
        _procesadorPagos.ProcesarPago(orden, total);

        // Generar y enviar la factura utilizando el generador de facturas inyectado.
        _generadorFacturas.GenerarFactura(orden);

        Console.WriteLine($"[Servicio Ordenes] Orden para el cliente {orden.Cliente.Nombre} procesada con éxito.");
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        // Crear algunos productos
        var producto1 = new Producto("Laptop Dell XPS 15", 1899.99m);
        var producto2 = new Producto("Teclado Mecánico Logitech G915", 249.50m);
        var producto3 = new Producto("Monitor 4K LG 27UL850", 399.00m);

        // Crear un cliente
        var cliente1 = new Cliente("Ricardo Gómez", "ricardo.gomez@example.com");

        // Crear una orden para el cliente
        var orden1 = new Orden(cliente1);
        orden1.AgregarItem(producto1, 1);
        orden1.AgregarItem(producto2, 1);

        Console.WriteLine("--- Procesando la primera orden (Tarjeta de Crédito y Factura PDF) ---");
        IProcesadorPagos procesadorTarjeta = new ProcesadorPagosTarjetaCredito();
        IGeneradorFacturas generadorPDF = new GeneradorFacturasPDF();
        var servicioOrdenes1 = new ServicioOrdenes(procesadorTarjeta, generadorPDF);
        servicioOrdenes1.ProcesarOrden(orden1);
        Console.WriteLine("\n");

        // Crear otra orden para el mismo cliente
        var orden2 = new Orden(cliente1);
        orden2.AgregarItem(producto3, 2);

        Console.WriteLine("--- Procesando la segunda orden (PayPal y Factura por Email) ---");
        IProcesadorPagos procesadorPaypal = new ProcesadorPagosPaypal();
        IGeneradorFacturas generadorEmail = new GeneradorFacturasEmail();
        var servicioOrdenes2 = new ServicioOrdenes(procesadorPaypal, generadorEmail);
        servicioOrdenes2.ProcesarOrden(orden2);
    }
}