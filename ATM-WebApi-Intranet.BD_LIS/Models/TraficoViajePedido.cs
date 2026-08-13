using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoViajePedido
{
    public int IdConsecutivo { get; set; }

    public int IdArea { get; set; }

    public int NoViaje { get; set; }

    public int IdAreapedido { get; set; }

    public int IdPedido { get; set; }

    public string? NoRevision { get; set; }

    public string? NoRemision { get; set; }

    public int IdPedidopk { get; set; }

    public int Orden { get; set; }

    public int CargaComplementaria { get; set; }

    public string DatosTransbordo { get; set; } = null!;

    public int? NoTransferencia { get; set; }

    public virtual DespPedido IdPedidopkNavigation { get; set; } = null!;

    public virtual TraficoViaje TraficoViaje { get; set; } = null!;
}
