using System;

abstract class EstadoReserva
{
    public abstract string Nombre { get; }

    public virtual void Confirmar(Reserva r) =>
        Console.WriteLine($"No se puede confirmar: la reserva está {Nombre}");
    public virtual void Ingresar(Reserva r) =>
        Console.WriteLine($"No se puede ingresar: la reserva está {Nombre}");
    public virtual void Cancelar(Reserva r) =>
        Console.WriteLine($"No se puede cancelar: la reserva está {Nombre}");
    public virtual void Salir(Reserva r) =>
        Console.WriteLine($"No se puede registrar la salida: la reserva está {Nombre}");
    public virtual void MarcarAusente(Reserva r) =>
        Console.WriteLine($"No se puede marcar ausente: la reserva está {Nombre}");
}

class Pendiente : EstadoReserva
{
    public override string Nombre => "PENDIENTE";

    public override void Confirmar(Reserva r)
    {
        r.CambiarEstado(new Confirmada());
        Console.WriteLine($"Reserva confirmada: {r.Huesped}, habitación {r.Habitacion}");
    }
    public override void Ingresar(Reserva r) =>
        Console.WriteLine("No se puede ingresar: falta confirmar la reserva");
    public override void Cancelar(Reserva r)
    {
        r.CambiarEstado(new Cancelada());
        Console.WriteLine($"Reserva cancelada: {r.Huesped}");
    }

        
}

class Confirmada : EstadoReserva
{
    public override string Nombre => "CONFIRMADA";

    public override void Ingresar(Reserva r)
    {
        r.CambiarEstado(new Ocupada());
        Console.WriteLine($"Ingreso registrado: {r.Huesped} ocupa la {r.Habitacion}");
    }
    public override void Cancelar(Reserva r)
    {
        r.CambiarEstado(new Cancelada());
        Console.WriteLine($"Reserva cancelada: {r.Huesped}");
    }

        public override void MarcarAusente(Reserva r)
    {
        r.CambiarEstado(new NoSePresento());
        Console.WriteLine($"Reserva marcada como no presentada: {r.Huesped}");
    }
}

class Ocupada : EstadoReserva
{
    public override string Nombre => "OCUPADA";

    public override void Cancelar(Reserva r) =>
        Console.WriteLine("No se puede cancelar: el huésped ya ingresó");
    public override void Salir(Reserva r)
    {
        r.CambiarEstado(new Finalizada());
        Console.WriteLine($"Salida registrada: {r.Huesped} deja la {r.Habitacion}");
        r.NotificarSalida();
    }
}

class Finalizada : EstadoReserva { public override string Nombre => "FINALIZADA"; }
class Cancelada  : EstadoReserva { public override string Nombre => "CANCELADA"; }
class NoSePresento : EstadoReserva { public override string Nombre => "NO_SE_PRESENTO"; }