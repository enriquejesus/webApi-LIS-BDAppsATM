using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasLocalidad
{
    public int IdLocalidad { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<ComprasProvlocalidad> ComprasProvlocalidads { get; set; } = new List<ComprasProvlocalidad>();
}
