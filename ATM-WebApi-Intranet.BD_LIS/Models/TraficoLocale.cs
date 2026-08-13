using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoLocale
{
    public string IdUnidad { get; set; } = null!;

    public string? IdRemolque1 { get; set; }

    public string? IdRemolque2 { get; set; }

    public int? IdOrigen { get; set; }

    public int? IdDestino { get; set; }

    public int? IdDestinatario { get; set; }

    public int? Peso { get; set; }

    public int? IdFraccion { get; set; }

    public string? NumGuia { get; set; }

    public string? NumRemision { get; set; }

    public DateTime? FecRep { get; set; }

    public DateTime? FecComp { get; set; }

    public int? IdCliente { get; set; }

    public int? IdPedido { get; set; }

    public DateTime? FOll { get; set; }

    public DateTime? FOs { get; set; }

    public DateTime? FTill { get; set; }

    public DateTime? FTis { get; set; }

    public DateTime? FDll { get; set; }

    public DateTime? FDs { get; set; }

    public int? IdOperador { get; set; }

    public string? Coments { get; set; }

    public string? TipoViaje { get; set; }
}
