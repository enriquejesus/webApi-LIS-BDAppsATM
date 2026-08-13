using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VideoClasificacion
{
    public int IdClasificacion { get; set; }

    public string? Descripcion { get; set; }

    public virtual ICollection<Video> Videos { get; set; } = new List<Video>();
}
