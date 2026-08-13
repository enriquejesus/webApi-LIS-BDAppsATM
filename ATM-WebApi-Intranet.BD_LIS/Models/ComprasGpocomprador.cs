using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasGpocomprador
{
    public int IdGpocomprador { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<ComprasComprador> ComprasCompradors { get; set; } = new List<ComprasComprador>();

    public virtual ICollection<ComprasGpocompradordet> ComprasGpocompradordets { get; set; } = new List<ComprasGpocompradordet>();
}
