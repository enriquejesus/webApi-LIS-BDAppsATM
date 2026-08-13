using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioParaReparar
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdVale { get; set; }

    public int IdProveedor { get; set; }

    public int? IdEntrego { get; set; }

    public int? IdAutorizo { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? Fecha { get; set; }

    public string? Observaciones { get; set; }

    public string? IdTipo { get; set; }

    public string? Status { get; set; }

    public DateTime? FechaPrometida { get; set; }

    public int? IdAreaDestino { get; set; }

    public int? IdDeptoDestino { get; set; }

    public int? EdoDoc { get; set; }

    public DateTime? FechaEdoDoc { get; set; }

    public string? MandarACompras { get; set; }

    public int? IdAreaRequisicion { get; set; }

    public int? IdRequisicion { get; set; }

    public string? TipoRequisicion { get; set; }

    public int? IdAreaOrden { get; set; }

    public int? IdSolicito { get; set; }

    public string? Idcr1 { get; set; }

    public string? Idcr2 { get; set; }

    public string? Idcr3 { get; set; }

    public string? Idcr4 { get; set; }

    public string? Idcr5 { get; set; }

    public string? Idcr6 { get; set; }

    public string? NumProveedor { get; set; }

    public string? NomProveedor { get; set; }

    public string? NumEntrego { get; set; }

    public string? NomEntrego { get; set; }

    public string? NumAutorizo { get; set; }

    public string? NomAutorizo { get; set; }

    public string? NumIngreso { get; set; }

    public string? NomIngreso { get; set; }

    public string? NumSolicito { get; set; }

    public string? NomSolicito { get; set; }

    public int? TipoCargo { get; set; }

    public int? IdLocalidad { get; set; }

    public int? IdAreacompras { get; set; }

    public int? IdSolicitud { get; set; }

    public int? Prioridad { get; set; }

    public int? IdRazon { get; set; }

    public string? Localidad { get; set; }

    public string? NoPoliza { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public int? IdMultiEmpresaDestino { get; set; }

    public int? IdMultiEmpresaCompras { get; set; }

    public virtual ICollection<InventarioParaRepD> InventarioParaRepDs { get; set; } = new List<InventarioParaRepD>();
}
