using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespRemolquecontrol
{
    public int IdControl { get; set; }

    public string IdLinea { get; set; } = null!;

    public int IdFianza { get; set; }

    public string IdRemolque { get; set; } = null!;

    public DateTime? FInicio { get; set; }

    public DateTime? FFin { get; set; }

    public int? StatusControl { get; set; }

    public DateTime FechaIngreso { get; set; }

    public DateTime? FTerminado { get; set; }

    public int IdAreapedidoImpo { get; set; }

    public int IdPedidoImpo { get; set; }

    public int IdAreapedidoExpo { get; set; }

    public int IdPedidoExpo { get; set; }

    public int IdTransportistaImpo { get; set; }

    public int IdTransportistaExpo { get; set; }

    public int IdPedidopkImpo { get; set; }

    public int IdPedidopkExpo { get; set; }

    public virtual ICollection<DespRemolquesHistoriastatus> DespRemolquesHistoriastatuses { get; set; } = new List<DespRemolquesHistoriastatus>();

    public virtual ICollection<DespThermoalarma> DespThermoalarmas { get; set; } = new List<DespThermoalarma>();

    public virtual ICollection<DespThermocomb> DespThermocombs { get; set; } = new List<DespThermocomb>();

    public virtual DespFianza IdFianzaNavigation { get; set; } = null!;

    public virtual DespPedido IdPedidopkExpoNavigation { get; set; } = null!;

    public virtual DespPedido IdPedidopkImpoNavigation { get; set; } = null!;

    public virtual DespTransportistum IdTransportistaExpoNavigation { get; set; } = null!;

    public virtual DespTransportistum IdTransportistaImpoNavigation { get; set; } = null!;
}
