using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoClienteExtCred
{
    public int IdExtcredito { get; set; }

    public string IdUsuario { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public int IdCliente { get; set; }

    public string Estatus { get; set; } = null!;

    public decimal MontoCredito { get; set; }

    public decimal MontoAdvertencia { get; set; }

    public int TipoCredito { get; set; }

    public int CantDoctos { get; set; }

    public int CantDoctosadv { get; set; }

    public DateTime FechaVencimiento { get; set; }

    public virtual TraficoCliente IdClienteNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdUsuarioNavigation { get; set; } = null!;
}
