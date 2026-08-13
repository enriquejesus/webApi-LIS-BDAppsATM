using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoCodigosFalla
{
    public string IdCodigoFalla { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<InventarioBienesSerD> InventarioBienesSerDs { get; set; } = new List<InventarioBienesSerD>();

    public virtual ICollection<MttoDetalleOrden> MttoDetalleOrdens { get; set; } = new List<MttoDetalleOrden>();
}
