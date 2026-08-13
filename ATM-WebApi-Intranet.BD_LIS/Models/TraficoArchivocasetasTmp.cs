using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoArchivocasetasTmp
{
    public int Consecutivo { get; set; }

    public string NumTarjeta { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public string Archivo { get; set; } = null!;

    public int? IdCasetafact { get; set; }

    public string? Periodo { get; set; }

    public int? IdProveedor { get; set; }

    public int? Clase { get; set; }

    public string? NombreCaseta { get; set; }

    public string? NombreCarril { get; set; }

    public decimal? MontoImporte { get; set; }

    public int? IdCasetaviaje { get; set; }

    public int? IdCasetafactreconocido { get; set; }

    public string? NoPoliza { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public int? StatusArchivo { get; set; }

    public int? IdAreafacturacion { get; set; }
}
