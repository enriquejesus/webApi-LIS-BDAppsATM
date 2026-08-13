using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasSolicitud
{
    public int IdAreasolicitud { get; set; }

    public int IdDeptosolicitud { get; set; }

    public int IdSolicitud { get; set; }

    public DateTime Fecha { get; set; }

    public int? IdSolicito { get; set; }

    public int IdAreacompras { get; set; }

    public int? IdAreaalmacen { get; set; }

    public int? IdAutorizo { get; set; }

    public string IdIngreso { get; set; } = null!;

    public int? IdAlmacen { get; set; }

    public int Estado { get; set; }

    public DateTime FechaEdo { get; set; }

    public int Prioridad { get; set; }

    public int Tiposol { get; set; }

    public string? Observaciones { get; set; }

    public int? IdAreappto { get; set; }

    public int? IdTipoppto { get; set; }

    public int? IdRenglonppto { get; set; }

    public int? IdConceptoppto { get; set; }

    public int? Mesppto { get; set; }

    public int? IdProductoppto { get; set; }

    public int? IdSubtipoppto { get; set; }

    public int? IdTiponegocio { get; set; }

    public int? IdCanal { get; set; }

    public int? IdSubcanal { get; set; }

    public int? TipoOrigen { get; set; }

    public int? DocAreaorigen { get; set; }

    public int? DocOrigen { get; set; }

    public int? IdSucursal { get; set; }

    public int? IdOrden { get; set; }

    public string? IdUnidad { get; set; }

    public string? Esn { get; set; }

    public int IdKit { get; set; }

    public int? IdMultiEmpresaSolicitud { get; set; }

    public int? IdMultiEmpresaCompras { get; set; }

    public int? IdMultiEmpresaAlmacen { get; set; }

    public int? EsEditable { get; set; }

    public int IdOrdenMtto { get; set; }

    public decimal? CostoTotalEstimado { get; set; }

    public int IdEstatusSolcompra { get; set; }

    public virtual ICollection<ComprasSolicituddet> ComprasSolicituddets { get; set; } = new List<ComprasSolicituddet>();

    public virtual InventarioAlmacenKitsInsumo IdKitNavigation { get; set; } = null!;
}
