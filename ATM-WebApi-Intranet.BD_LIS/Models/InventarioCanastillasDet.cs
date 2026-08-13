using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioCanastillasDet
{
    public int IdCanastilla { get; set; }

    public int Consecutivo { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public int Consignacion { get; set; }

    public int IdSolicitud { get; set; }

    public int ConsecutivoSolicitud { get; set; }

    public string EstatusCanastilla { get; set; } = null!;

    public decimal CantidadSurtida { get; set; }
}
