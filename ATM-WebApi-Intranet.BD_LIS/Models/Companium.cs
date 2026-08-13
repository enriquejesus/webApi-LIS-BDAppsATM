using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Companium
{
    public int IdCompania { get; set; }

    public string Nombre { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public string NombreCorto { get; set; } = null!;

    public string? SegmentoContable { get; set; }

    public virtual ICollection<CCaja> CCajas { get; set; } = new List<CCaja>();

    public virtual ICollection<ComprasOrden> ComprasOrdens { get; set; } = new List<ComprasOrden>();

    public virtual ICollection<CxpProveedor> CxpProveedors { get; set; } = new List<CxpProveedor>();

    public virtual ICollection<CxpSolcheque> CxpSolcheques { get; set; } = new List<CxpSolcheque>();

    public virtual ICollection<Empresa> Empresas { get; set; } = new List<Empresa>();

    public virtual ICollection<GeneralArea> GeneralAreas { get; set; } = new List<GeneralArea>();

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;

    public virtual ICollection<InventarioConsumo> InventarioConsumos { get; set; } = new List<InventarioConsumo>();

    public virtual ICollection<MttoUnidade> MttoUnidades { get; set; } = new List<MttoUnidade>();

    public virtual ICollection<PersonalPersonal> PersonalPersonals { get; set; } = new List<PersonalPersonal>();

    public virtual ICollection<TraficoAnticipo> TraficoAnticipos { get; set; } = new List<TraficoAnticipo>();

    public virtual ICollection<TraficoBanco> TraficoBancos { get; set; } = new List<TraficoBanco>();

    public virtual ICollection<TraficoCliente> TraficoClientes { get; set; } = new List<TraficoCliente>();

    public virtual ICollection<TraficoCombustible> TraficoCombustibles { get; set; } = new List<TraficoCombustible>();

    public virtual ICollection<TraficoGuium> TraficoGuia { get; set; } = new List<TraficoGuium>();

    public virtual ICollection<TraficoGuiaCancel> TraficoGuiaCancels { get; set; } = new List<TraficoGuiaCancel>();

    public virtual ICollection<TraficoLiquidacion> TraficoLiquidacionIdCompaniaNavigations { get; set; } = new List<TraficoLiquidacion>();

    public virtual ICollection<TraficoLiquidacion> TraficoLiquidacionIdCompaniaOpNavigations { get; set; } = new List<TraficoLiquidacion>();

    public virtual ICollection<TraficoNotaCargo> TraficoNotaCargos { get; set; } = new List<TraficoNotaCargo>();

    public virtual ICollection<TraficoNotaCreditog> TraficoNotaCreditogs { get; set; } = new List<TraficoNotaCreditog>();

    public virtual ICollection<TraficoNotaCredito> TraficoNotaCreditos { get; set; } = new List<TraficoNotaCredito>();

    public virtual ICollection<TraficoProveedor> TraficoProveedors { get; set; } = new List<TraficoProveedor>();

    public virtual ICollection<TraficoSerieGuium> TraficoSerieGuia { get; set; } = new List<TraficoSerieGuium>();

    public virtual ICollection<TraficoSeries> TraficoSeries { get; set; } = new List<TraficoSeries>();
}
