using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SacVideo
{
    public int IdVideo { get; set; }

    public string Descripcion { get; set; } = null!;

    public string Duracion { get; set; } = null!;

    public string RutaVideo { get; set; } = null!;

    public virtual ICollection<SacVideosCliente> SacVideosClientes { get; set; } = new List<SacVideosCliente>();
}
