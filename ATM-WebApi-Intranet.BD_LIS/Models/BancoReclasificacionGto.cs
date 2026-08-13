using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoReclasificacionGto
{
    public int IdCheque { get; set; }

    public byte TipoReclasificacion { get; set; }

    public decimal? MontoSalario { get; set; }

    public decimal? MontoAnticipo { get; set; }

    public virtual ICollection<BancoReclasificacionGtoDet> BancoReclasificacionGtoDets { get; set; } = new List<BancoReclasificacionGtoDet>();

    public virtual BancoCheque IdChequeNavigation { get; set; } = null!;
}
