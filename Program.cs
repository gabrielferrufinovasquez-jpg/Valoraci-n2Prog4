using System;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = System.Text.Encoding.UTF8;

static Reserva Nueva(string huesped, string habitacion)
{
    var r = new Reserva(huesped, habitacion);
    r.Suscribir(new Limpieza());
    r.Suscribir(new Facturacion());
    r.Suscribir(new Recepcion());
    return r;
}

var reserva = Nueva("Familia Suárez", "204");
reserva.Ingresar();
reserva.Confirmar();
reserva.Ingresar();
reserva.Cancelar();
reserva.Salir();
reserva.Salir();

var otra = Nueva("Pedro Lima", "110");
otra.Cancelar();
otra.Confirmar();
Console.WriteLine();
Console.WriteLine("--- Prueba cambio 1: NO_SE_PRESENTO ---");
var tercera = Nueva("Ana Rojas", "301");
tercera.Confirmar();
tercera.MarcarAusente();
tercera.Ingresar();

Console.WriteLine("--- Prueba cambio 2: Encuesta ---");
var cuarta = Nueva("Luis Méndez", "402");
cuarta.Suscribir(new Encuesta());
cuarta.Confirmar();
cuarta.Ingresar();
cuarta.Salir();