using System.Collections.Generic;

class Reserva
{
    private EstadoReserva estado = new Pendiente();
    private readonly List<IObservadorSalida> observadores = new();

    public string Huesped { get; }
    public string Habitacion { get; }

    public Reserva(string huesped, string habitacion)
    {
        Huesped = huesped;
        Habitacion = habitacion;
    }

    public void CambiarEstado(EstadoReserva nuevo) => estado = nuevo;
    public void Suscribir(IObservadorSalida o) => observadores.Add(o);
    public void NotificarSalida()
    {
        foreach (var o in observadores) o.AlSalir(this);
    }

    public void Confirmar() => estado.Confirmar(this);
    public void Ingresar() => estado.Ingresar(this);
    public void Cancelar() => estado.Cancelar(this);
    public void Salir() => estado.Salir(this);
    public void MarcarAusente() => estado.MarcarAusente(this);
}