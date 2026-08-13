using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespThermocomb
{
    public int IdThermocomb { get; set; }

    public int IdEstacion { get; set; }

    public DateTime Fecha { get; set; }

    public decimal Cantidad { get; set; }

    public int EdoDoc { get; set; }

    public DateTime? FechaEdoDoc { get; set; }

    public decimal? HrsTotal { get; set; }

    public decimal Temperatura { get; set; }

    public int Inicio { get; set; }

    public decimal HrsTrabajadas { get; set; }

    public int OrigenDoc { get; set; }

    public string IdRemolque { get; set; } = null!;

    public string IdLinea { get; set; } = null!;

    public int IdDoc { get; set; }

    public decimal Total { get; set; }

    public decimal PrecioLitro { get; set; }

    public string IdUsuario { get; set; } = null!;

    public int IdControl { get; set; }

    public int StatusControl { get; set; }

    public int IdPersonal { get; set; }

    public decimal Subtotal { get; set; }

    public decimal Iva { get; set; }

    public string? Observaciones { get; set; }

    public virtual ICollection<DespThermoalarma> DespThermoalarmas { get; set; } = new List<DespThermoalarma>();

    public virtual DespRemolquecontrol IdControlNavigation { get; set; } = null!;

    public virtual PersonalPersonal IdPersonalNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdUsuarioNavigation { get; set; } = null!;
}
