using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Bandera
{
    public int IdBandera { get; set; }

    public string Nombre { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string Medida { get; set; } = null!;

    public virtual ICollection<BanderaDetalle> BanderaDetalles { get; set; } = new List<BanderaDetalle>();
}
