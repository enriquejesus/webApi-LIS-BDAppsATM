using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralPai
{
    public int IdPais { get; set; }

    public string ClavePais { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public string? CPais { get; set; }

    public string? CNombre { get; set; }

    public virtual ICollection<ComprasProveedor> ComprasProveedors { get; set; } = new List<ComprasProveedor>();

    public virtual ICollection<ComprasProvlocalidad> ComprasProvlocalidads { get; set; } = new List<ComprasProvlocalidad>();

    public virtual ICollection<DespLinea> DespLineas { get; set; } = new List<DespLinea>();

    public virtual ICollection<GeneralArea> GeneralAreas { get; set; } = new List<GeneralArea>();

    public virtual ICollection<GeneralEstado> GeneralEstados { get; set; } = new List<GeneralEstado>();

    public virtual ICollection<TercerosOperadore> TercerosOperadores { get; set; } = new List<TercerosOperadore>();

    public virtual ICollection<TercerosTercero> TercerosTerceros { get; set; } = new List<TercerosTercero>();

    public virtual ICollection<TraficoClienteNotificado> TraficoClienteNotificados { get; set; } = new List<TraficoClienteNotificado>();

    public virtual ICollection<TraficoGuiaAdicionale> TraficoGuiaAdicionales { get; set; } = new List<TraficoGuiaAdicionale>();
}
