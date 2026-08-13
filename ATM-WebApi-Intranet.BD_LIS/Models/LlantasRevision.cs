using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LlantasRevision
{
    public int IdRevision { get; set; }

    public string IdUnidad { get; set; } = null!;

    public DateTime FechaRevision { get; set; }

    public int Kms { get; set; }

    public int KmsRevision { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual MttoUnidade IdUnidadNavigation { get; set; } = null!;

    public virtual ICollection<LlantasRevisionDetalle> LlantasRevisionDetalles { get; set; } = new List<LlantasRevisionDetalle>();
}
