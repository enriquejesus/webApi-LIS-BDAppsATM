using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasOrdensolicitud
{
    public int IdAreaOrden { get; set; }

    public int IdOrdenCompra { get; set; }

    public int Renglonorden { get; set; }

    public decimal CantidadOrdenada { get; set; }

    public int IdAreasolicitud { get; set; }

    public int IdDeptosolicitud { get; set; }

    public int IdSolicitud { get; set; }

    public int Renglonsolicitud { get; set; }

    public int? Agrupar { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public virtual ComprasOrdenDetalle ComprasOrdenDetalle { get; set; } = null!;

    public virtual ComprasSolicituddet ComprasSolicituddet { get; set; } = null!;
}
