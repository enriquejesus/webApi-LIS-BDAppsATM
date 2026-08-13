using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsCliente
{
    public int IdCliente { get; set; }

    public int IdTarifa { get; set; }

    public string TipoCredito { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public int DiasCredito { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaModificacion { get; set; }

    public string IdModifico { get; set; } = null!;

    public int IdTipocredito { get; set; }

    public int IdPlaza { get; set; }

    public DateTime? FechaUltimoServicio { get; set; }

    public string Revisionenentrega { get; set; } = null!;

    public string? Paga { get; set; }

    public string? Email2 { get; set; }

    public int IdFormaPago { get; set; }

    public virtual ICollection<ConsRemiDestiCliente> ConsRemiDestiClienteIdClienteNavigations { get; set; } = new List<ConsRemiDestiCliente>();

    public virtual ICollection<ConsRemiDestiCliente> ConsRemiDestiClienteIdRemitenteDestinatarioNavigations { get; set; } = new List<ConsRemiDestiCliente>();

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual SatMetodoPago IdFormaPagoNavigation { get; set; } = null!;

    public virtual TraficoPlaza IdPlazaNavigation { get; set; } = null!;

    public virtual ConsTarifa IdTarifaNavigation { get; set; } = null!;

    public virtual ConsTipocredito IdTipocreditoNavigation { get; set; } = null!;
}
