using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioInvCiclico
{
    public decimal IdArea { get; set; }

    public decimal IdAlmacen { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public string? UnidadMedida { get; set; }

    public DateTime? Fecha { get; set; }

    public string? TipoCiclo { get; set; }
}
