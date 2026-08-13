using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VDespremolquesamericanos01
{
    public string IdLinea { get; set; } = null!;

    public string IdRemolque { get; set; } = null!;

    public string DescTipo { get; set; } = null!;

    public string DescMarca { get; set; } = null!;

    public int IdPedidoImpo { get; set; }

    public DateTime? FechaImpo { get; set; }

    public string PlazaOrigenImpo { get; set; } = null!;

    public string? EstadoOrigenImpo { get; set; }

    public string? NumPlazaextOriimpo { get; set; }

    public string? PlazaextOriimpo { get; set; }

    public string ClienteImpo { get; set; } = null!;

    public string? NumClientextImpo { get; set; }

    public string? NombreextClienteimpo { get; set; }

    public string? Posicion { get; set; }

    public string? StatusRem { get; set; }

    public DateTime? FechaEstatus { get; set; }

    public int IdPedidoExpo { get; set; }

    public DateTime? FechaExpo { get; set; }

    public string PlazaDestinoExpo { get; set; } = null!;

    public string? EstadoDestinoExpo { get; set; }

    public string? NumPlazaextDestexpo { get; set; }

    public string? PlazaextDestexpo { get; set; }

    public string ClienteExpo { get; set; } = null!;

    public string? NumClientextExpo { get; set; }

    public string? NombreextClienteexpo { get; set; }

    public string NumFianza { get; set; } = null!;

    public DateTime? FVencimiento { get; set; }

    public string PlazaDestinoImpo { get; set; } = null!;

    public string? EstadoDestinoImpo { get; set; }

    public string? NumPlazaextDestimpo { get; set; }

    public string? PlazaextDestimpo { get; set; }

    public string PlazaOrigenExpo { get; set; } = null!;

    public string? EstadoOrigenExpo { get; set; }

    public string? NumPlazaextOriexpo { get; set; }

    public string? PlazaextOriexpo { get; set; }

    public int IdControl { get; set; }

    public string NumTransportistaImpo { get; set; } = null!;

    public string Nombretranportistaimpo { get; set; } = null!;

    public string NumTransportistaExpo { get; set; } = null!;

    public string Nombretranportistaexpo { get; set; } = null!;

    public int? StatusControl { get; set; }

    public int IdStatusRem { get; set; }

    public DateTime? CitaClienteImpo { get; set; }

    public DateTime? CitaClienteExpo { get; set; }
}
