using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoOstesCausaLib
{
    public int IdCausa { get; set; }

    public string? Descripcion { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public virtual SeguridadUsuario? IdIngresoNavigation { get; set; }

    public virtual ICollection<InventarioBienesSer> InventarioBienesSers { get; set; } = new List<InventarioBienesSer>();
}
