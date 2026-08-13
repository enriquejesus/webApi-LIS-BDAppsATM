using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VwAtmDesempenoInterno
{
    public int NoViaje { get; set; }

    public int? IdOperador { get; set; }

    public string NombreOperador { get; set; } = null!;

    public int IdCliente { get; set; }

    public string NombreClientePaga { get; set; } = null!;

    public int IdRuta { get; set; }

    public string DescRuta { get; set; } = null!;

    public string PlazaOrigen { get; set; } = null!;

    public string PlazaDestino { get; set; } = null!;

    public string? ZonaOrigen { get; set; }

    public string? ZonaDestino { get; set; }

    public string? Unidad { get; set; }

    public string? IdRemolque1 { get; set; }

    public string? IdDolly { get; set; }

    public string? IdRemolque2 { get; set; }

    public DateOnly? FechaKey { get; set; }

    public int? Anio { get; set; }

    public string? MesNombre { get; set; }

    public int? MesNumero { get; set; }

    public string Estatus { get; set; } = null!;

    public string StatusViajeTexto { get; set; } = null!;

    public string EstatusViajeTexto { get; set; } = null!;

    public string MotivoDiagnostico { get; set; } = null!;

    public int? CumplimientoBit { get; set; }

    public double? HrsAtmDespacho { get; set; }

    public double? HrsAtmPosicionamiento { get; set; }

    public double? HrsAtmViajeEfectivo { get; set; }

    public double? HrsAtmLiquidacion { get; set; }

    public double? HrsCliEsperaCarga { get; set; }

    public double? HrsCliManiobraCarga { get; set; }

    public double? HrsCliEsperaDestino { get; set; }

    public double? HrsCliManiobraDescarga { get; set; }
}
