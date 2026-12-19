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