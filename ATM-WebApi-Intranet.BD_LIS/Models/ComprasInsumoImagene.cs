using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasInsumoImagene
{
    public int IdInsumoImagen { get; set; }

    public string IdInsumo { get; set; } = null!;

    public byte[] ImagenInsumo { get; set; } = null!;

    public string? NombreImagen { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }
}
