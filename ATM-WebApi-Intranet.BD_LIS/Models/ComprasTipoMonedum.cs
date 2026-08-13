using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasTipoMonedum
{
    public int IdTipoMoneda { get; set; }

    public string? Descripcion { get; set; }

    public string LeyendaMoneda { get; set; } = null!;

    public string BanderaMoneda { get; set; } = null!;

    public decimal? TipoCambio { get; set; }

    public DateTime FechaCambio { get; set; }

    public int? IdMonedaBase { get; set; }

    public string? CaracterMoneda { get; set; }

    public string Codigo { get; set; } = null!;

    public virtual ICollection<ConsFactura> ConsFacturas { get; set; } = new List<ConsFactura>();

    public virtual ICollection<ConsTarifa> ConsTarifas { get; set; } = new List<ConsTarifa>();

    public virtual ICollection<GeneralTipocambio> GeneralTipocambios { get; set; } = new List<GeneralTipocambio>();

    public virtual ICollection<TlocalDemorasCpto> TlocalDemorasCptos { get; set; } = new List<TlocalDemorasCpto>();

    public virtual ICollection<TlocalEntrega> TlocalEntregas { get; set; } = new List<TlocalEntrega>();

    public virtual ICollection<TlocalPuentesCasetum> TlocalPuentesCaseta { get; set; } = new List<TlocalPuentesCasetum>();

    public virtual ICollection<TlocalSolicitud> TlocalSolicitudIdMonedaMovNavigations { get; set; } = new List<TlocalSolicitud>();

    public virtual ICollection<TlocalSolicitud> TlocalSolicitudIdTipoMonedaNavigations { get; set; } = new List<TlocalSolicitud>();

    public virtual ICollection<TlocalTarifaDetalle> TlocalTarifaDetalles { get; set; } = new List<TlocalTarifaDetalle>();

    public virtual ICollection<TlocalTarifa> TlocalTarifaIdMonedaMovNavigations { get; set; } = new List<TlocalTarifa>();

    public virtual ICollection<TlocalTarifa> TlocalTarifaIdTipoMonedaNavigations { get; set; } = new List<TlocalTarifa>();

    public virtual ICollection<TraficoAnticipo> TraficoAnticipos { get; set; } = new List<TraficoAnticipo>();

    public virtual ICollection<TraficoArchivocaseta> TraficoArchivocaseta { get; set; } = new List<TraficoArchivocaseta>();

    public virtual ICollection<TraficoCartaCobro> TraficoCartaCobros { get; set; } = new List<TraficoCartaCobro>();

    public virtual ICollection<TraficoCasetum> TraficoCaseta { get; set; } = new List<TraficoCasetum>();

    public virtual ICollection<TraficoCpac> TraficoCpacs { get; set; } = new List<TraficoCpac>();

    public virtual ICollection<TraficoFacturaIave> TraficoFacturaIaves { get; set; } = new List<TraficoFacturaIave>();

    public virtual ICollection<TraficoGuium> TraficoGuia { get; set; } = new List<TraficoGuium>();

    public virtual ICollection<TraficoLiquidacion> TraficoLiquidacions { get; set; } = new List<TraficoLiquidacion>();

    public virtual ICollection<TraficoProveedorCasetum> TraficoProveedorCaseta { get; set; } = new List<TraficoProveedorCasetum>();

    public virtual ICollection<TraficoProveedor> TraficoProveedors { get; set; } = new List<TraficoProveedor>();

    public virtual ICollection<TraficoRenglonLiquidacion> TraficoRenglonLiquidacions { get; set; } = new List<TraficoRenglonLiquidacion>();

    public virtual ICollection<Transferencium> Transferencia { get; set; } = new List<Transferencium>();
}
