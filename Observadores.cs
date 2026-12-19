using System;

interface IObservadorSalida
{
    void AlSalir(Reserva r);
}

class Limpieza : IObservadorSalida
{
    public void AlSalir(Reserva r) =>
        Console.WriteLine($"  [Limpieza] Preparar la habitación {r.Habitacion}");
}

class Facturacion : IObservadorSalida
{
    public void AlSalir(Reserva r) =>
        Console.WriteLine($"  [Facturación] Emitir la factura de {r.Huesped}");
}

class Recepcion : IObservadorSalida
{
    public void AlSalir(Reserva r) =>
        Console.WriteLine($"  [Recepción] Habitación {r.Habitacion} libre desde mañana");
}

class Encuesta : IObservadorSalida
{
    public void AlSalir(Reserva r) =>
        Console.WriteLine($"  [Encuesta] Enviar encuesta de satisfacción a {r.Huesped}");
}