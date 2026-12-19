// Valoración 02 - Caso 5: Hotel Mirador del Piraí
// El programa funciona. El problema es lo que cuesta cambiarlo.
using System;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = System.Text.Encoding.UTF8;

var reserva = new Reserva("Familia Suárez", "204");
reserva.Ingresar();
reserva.Confirmar();
reserva.Ingresar();
reserva.Cancelar();
reserva.Salir();
reserva.Salir();

var otra = new Reserva("Pedro Lima", "110");
otra.Cancelar();
otra.Confirmar();

class Reserva
{
    private readonly string huesped;
    private readonly string habitacion;
    private string estado = "PENDIENTE";

    public Reserva(string huesped, string habitacion)
    {
        this.huesped = huesped;
        this.habitacion = habitacion;
    }

    public void Confirmar()
    {
        if (estado == "PENDIENTE")
        {
            estado = "CONFIRMADA";
            Console.WriteLine($"Reserva confirmada: {huesped}, habitación {habitacion}");
        }
        else
        {
            Console.WriteLine($"No se puede confirmar: la reserva está {estado}");
        }
    }

    public void Ingresar()
    {
        if (estado == "CONFIRMADA")
        {
            estado = "OCUPADA";
            Console.WriteLine($"Ingreso registrado: {huesped} ocupa la {habitacion}");
        }
        else if (estado == "PENDIENTE")
        {
            Console.WriteLine("No se puede ingresar: falta confirmar la reserva");
        }
        else
        {
            Console.WriteLine($"No se puede ingresar: la reserva está {estado}");
        }
    }

    public void Cancelar()
    {
        if (estado == "PENDIENTE" || estado == "CONFIRMADA")
        {
            estado = "CANCELADA";
            Console.WriteLine($"Reserva cancelada: {huesped}");
        }
        else if (estado == "OCUPADA")
        {
            Console.WriteLine("No se puede cancelar: el huésped ya ingresó");
        }
        else
        {
            Console.WriteLine($"No se puede cancelar: la reserva está {estado}");
        }
    }

    public void Salir()
    {
        if (estado == "OCUPADA")
        {
            estado = "FINALIZADA";
            Console.WriteLine($"Salida registrada: {huesped} deja la {habitacion}");
            Console.WriteLine($"  [Limpieza] Preparar la habitación {habitacion}");
            Console.WriteLine($"  [Facturación] Emitir la factura de {huesped}");
            Console.WriteLine($"  [Recepción] Habitación {habitacion} libre desde mañana");
        }
        else
        {
            Console.WriteLine($"No se puede registrar la salida: la reserva está {estado}");
        }
    }
}