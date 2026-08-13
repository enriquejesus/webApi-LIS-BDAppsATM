using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AtmEvidenciasFull
{
    public int IdEvidencia { get; set; }

    public int NoGuia { get; set; }

    public string? Remisión { get; set; }

    public string? Talon { get; set; }

    public string? Pc { get; set; }

    public string? Pd { get; set; }

    public string? Tercería { get; set; }

    public string? Observaciones { get; set; }

    public string? TipoEvidencia { get; set; }

    public string? FacturadoEn { get; set; }

    public string? Casetas { get; set; }

    public string? Hp { get; set; }

    public string? Tgc { get; set; }

    public string? Ogc { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public string Origen { get; set; } = null!;

    public string Destino { get; set; } = null!;

    public string Cliente { get; set; } = null!;

    public string Operador { get; set; } = null!;

    public string NumGuia { get; set; } = null!;

    public string? Cfdi { get; set; }

    public int NoViaje { get; set; }

    public string? Producto { get; set; }

    public string? IdUnidad { get; set; }

    public string? Basculas { get; set; }

    public int? IdArea { get; set; }

    public int? NoLiquidacion { get; set; }

    public string? Demoras { get; set; }

    public string? Mantenimiento { get; set; }

    public string? Llantas { get; set; }

    public string? Pension { get; set; }
}
