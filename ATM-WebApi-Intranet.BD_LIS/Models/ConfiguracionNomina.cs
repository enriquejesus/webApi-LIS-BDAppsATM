using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConfiguracionNomina
{
    public int IdEmpresa { get; set; }

    public string FormatoFecha { get; set; } = null!;

    public int IdIdioma { get; set; }

    public string Region { get; set; } = null!;

    public int Moneda { get; set; }

    public string SeparadorMiles { get; set; } = null!;

    public string SeparadorDecimales { get; set; } = null!;

    public int IdEmpresaOrigen { get; set; }

    public int SistemaOrigen { get; set; }

    public DateTime FechaActualizacion { get; set; }

    public string RutaArchivo { get; set; } = null!;
}
