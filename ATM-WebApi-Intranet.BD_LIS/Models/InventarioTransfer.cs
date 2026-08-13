using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioTransfer
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdTransferencia { get; set; }

    public DateTime? Fecha { get; set; }

    public int? IdAutorizo { get; set; }

    public int? IdElaboro { get; set; }

    public int? IdEntrego { get; set; }

    public int? IdAreaDestino { get; set; }

    public int? IdAlmacenDestino { get; set; }

    public string? IdIngreso { get; set; }

    public string? IdTipo { get; set; }

    public int? EdoDoc { get; set; }

    public DateTime? FechaEdoDoc { get; set; }

    public string? Status { get; set; }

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

    public string? NoPoliza { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public decimal? MontoTipoCambioDlls { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public int? IdMultiEmpresaDestino { get; set; }

    public virtual ICollection<InventarioTransferD> InventarioTransferDs { get; set; } = new List<InventarioTransferD>();

    public virtual ICollection<InventarioTransferSol> InventarioTransferSols { get; set; } = new List<InventarioTransferSol>();
}
