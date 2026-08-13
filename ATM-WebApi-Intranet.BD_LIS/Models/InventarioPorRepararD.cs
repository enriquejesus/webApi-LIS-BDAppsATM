using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioPorRepararD
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdEntrada { get; set; }

    public string IdInsumo { get; set; } = null!;

    public int Renglon { get; set; }

    public string EstadoInsumo { get; set; } = null!;

    public string NoEconomico { get; set; } = null!;

    public decimal? Cantidad { get; set; }

    public decimal? Costo { get; set; }

    public string? EstadoAnterior { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public virtual InventarioPorReparar InventarioPorReparar { get; set; } = null!;
}
