using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioDevo
{
    public int? EdoDoc { get; set; }

    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdVale { get; set; }

    public int? IdAreaOrden { get; set; }

    public int? IdOrdenCompra { get; set; }

    public int? IdFolioEntrada { get; set; }

    public int? IdAutorizo { get; set; }

    public int? IdProveedor { get; set; }

    public int? IdValeSalida { get; set; }

    public int? IdEntrego { get; set; }

    public int? IdRecibio { get; set; }

    public int? Tipodevo { get; set; }

    public int? TipoConsumo { get; set; }

    public int? TipoMtto { get; set; }

    public int? IdAreaOrdenmtto { get; set; }

    public int? IdAlmacenOrdenmtto { get; set; }

    public int? IdOrdenmtto { get; set; }

    public int? IdMotivodevo { get; set; }

    public int? IdLocalidad { get; set; }

    public DateTime? Fecha { get; set; }

    public DateTime? FechaEdoDoc { get; set; }

    public string? IdIngreso { get; set; }

    public string? Observaciones { get; set; }

    public string? AutorizaSalida { get; set; }

    public string? Vehiculo { get; set; }

    public string? Placas { get; set; }

    public string? Marca { get; set; }

    public string? DestinoA { get; set; }

    public string? Motivo { get; set; }

    public string? Idcr1 { get; set; }

    public string? Idcr2 { get; set; }

    public string? Idcr3 { get; set; }

    public string? Idcr4 { get; set; }

    public string? Idcr5 { get; set; }

    public string? Idcr6 { get; set; }

    public string? NumAutorizo { get; set; }

    public string? NomAutorizo { get; set; }

    public string? NumEntrego { get; set; }

    public string? NomEntrego { get; set; }

    public string? NumRecibio { get; set; }

    public string? NomRecibio { get; set; }

    public string? NomProveedor { get; set; }

    public string? IdUnidad { get; set; }

    public string? Stock { get; set; }

    public string? IdTipo { get; set; }

    public string? OrdenCompraReal { get; set; }

    public string? NoPoliza { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public int? Consideraconsulta { get; set; }

    public int? Devtotal { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public virtual ICollection<InventarioDevoDet> InventarioDevoDets { get; set; } = new List<InventarioDevoDet>();
}
