using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LisTmpInvkardex
{
    public DateTime FechaRegistro { get; set; }

    public short Spid { get; set; }

    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public string TipoDoc { get; set; } = null!;

    public int IdVale { get; set; }

    public int? RenglonVale { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public int Consignacion { get; set; }

    public string? NoEconomico { get; set; }

    public DateTime Fecha { get; set; }

    public double Cantidad { get; set; }

    public double? Precio { get; set; }

    public int EdoDoc { get; set; }

    public DateTime FechaEdoDoc { get; set; }

    public double CantidadInicio { get; set; }

    public double PromedioInicio { get; set; }

    public double CantidadFin { get; set; }

    public double? PromedioFin { get; set; }

    public string? UnidadMedida { get; set; }

    public string? ClaveFabrica { get; set; }

    public int? Movimientos { get; set; }

    public double CantEntradas { get; set; }

    public double CantSalidas { get; set; }

    public string? FolioRef { get; set; }

    public int? AreaDest { get; set; }

    public int? CiaDest { get; set; }

    public string? IdUnidad { get; set; }

    public int? IdProveedor { get; set; }

    public string? DescProv { get; set; }

    public DateTime? FechaFact { get; set; }

    public string? IdFactura { get; set; }

    public string? Ubicacion { get; set; }

    public int? ConsecutivoInsumo { get; set; }

    public string? NoPoliza { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public bool? IndContable { get; set; }

    public bool? IndContabilizado { get; set; }

    public bool? IndContabilizadoOtroPeriodo { get; set; }
}
