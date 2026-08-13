using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalSueldo
{
    public int IdTipoSueldo { get; set; }

    public decimal SueldoFijoDia { get; set; }

    public decimal MinDia { get; set; }

    public int TipoPago { get; set; }

    public string? Descripcion { get; set; }

    public int NoPercepcion { get; set; }

    public int? MinMov { get; set; }

    public virtual ICollection<TlocalCategoriaSueldo> TlocalCategoriaSueldos { get; set; } = new List<TlocalCategoriaSueldo>();

    public virtual ICollection<TlocalMovimiento> TlocalMovimientos { get; set; } = new List<TlocalMovimiento>();

    public virtual ICollection<TlocalNominaMov> TlocalNominaMovs { get; set; } = new List<TlocalNominaMov>();

    public virtual ICollection<TlocalSueldoDet> TlocalSueldoDets { get; set; } = new List<TlocalSueldoDet>();
}
