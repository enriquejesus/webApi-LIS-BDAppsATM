using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsTarifa
{
    public int IdTarifa { get; set; }

    public string Nombre { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public DateTime? FechaVencimiento { get; set; }

    public int ImpCuotaton { get; set; }

    public int ImpPesoprod { get; set; }

    public int IdTipoMoneda { get; set; }

    public virtual ICollection<ConsCliente> ConsClientes { get; set; } = new List<ConsCliente>();

    public virtual ICollection<ConsTarifaadicional> ConsTarifaadicionals { get; set; } = new List<ConsTarifaadicional>();

    public virtual ICollection<ConsTarifaforaneo> ConsTarifaforaneos { get; set; } = new List<ConsTarifaforaneo>();

    public virtual ICollection<ConsTarifalocal> ConsTarifalocals { get; set; } = new List<ConsTarifalocal>();

    public virtual ICollection<ConsTarifamaniobrasdet> ConsTarifamaniobrasdets { get; set; } = new List<ConsTarifamaniobrasdet>();

    public virtual ComprasTipoMonedum IdTipoMonedaNavigation { get; set; } = null!;
}
