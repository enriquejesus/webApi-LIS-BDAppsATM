using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoAccione
{
    public int IdAccion { get; set; }

    public string Descripcion { get; set; } = null!;

    public string? Garantia { get; set; }

    public string Editable { get; set; } = null!;

    public string SolicitaAceite { get; set; } = null!;

    public virtual ICollection<InventarioBienesSerD> InventarioBienesSerDs { get; set; } = new List<InventarioBienesSerD>();

    public virtual ICollection<MttoDetalleOrden> MttoDetalleOrdens { get; set; } = new List<MttoDetalleOrden>();

    public virtual ICollection<MttoExpressUnidadDetalle> MttoExpressUnidadDetalles { get; set; } = new List<MttoExpressUnidadDetalle>();

    public virtual ICollection<MttoFrecuentedet> MttoFrecuentedets { get; set; } = new List<MttoFrecuentedet>();

    public virtual ICollection<MttoTarea> MttoTareas { get; set; } = new List<MttoTarea>();
}
