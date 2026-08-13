using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoSolicitudDet
{
    public int IdSolicitud { get; set; }

    public int Consecutivo { get; set; }

    public string? IdActividad { get; set; }

    public string? IdInsumo { get; set; }

    public decimal? Cantidad { get; set; }

    public string? UnidadMedida { get; set; }

    public decimal CantidadSurtida { get; set; }

    public string? NoLlanta { get; set; }

    public int Consig { get; set; }

    public int IdDetalleOrden { get; set; }

    public string EstadoInsumo { get; set; } = null!;

    public string InsumoMarcado { get; set; } = null!;

    public string? NombreImagen { get; set; }

    public virtual MttoSolicitud IdSolicitudNavigation { get; set; } = null!;

    public virtual ICollection<MttoSolicitudDetLlanta> MttoSolicitudDetLlanta { get; set; } = new List<MttoSolicitudDetLlanta>();
}
