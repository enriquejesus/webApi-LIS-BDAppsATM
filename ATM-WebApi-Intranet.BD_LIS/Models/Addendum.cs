using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Addendum
{
    public int IdAddenda { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<AddendaDetalle> AddendaDetalles { get; set; } = new List<AddendaDetalle>();
}
