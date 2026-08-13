using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespRegistroEntsal
{
    public int IdEstacion { get; set; }

    public int? IdOperador { get; set; }

    public int? IdRemitente { get; set; }

    public int? IdDestinatario { get; set; }

    public string IdContenedor1 { get; set; } = null!;

    public string IdContenedor2 { get; set; } = null!;

    public int? IdGuia { get; set; }

    public string IdContenedor1b { get; set; } = null!;

    public int? IdCliente { get; set; }

    public string IdContenedor2b { get; set; } = null!;

    public int? IdAgentead { get; set; }

    public int? IdProducto { get; set; }

    public int? IdBodegaOri { get; set; }

    public int? IdBodegaDes { get; set; }

    public int? IdStatusRem1 { get; set; }

    public int? IdStatusRem2 { get; set; }

    public DateTime Fecha { get; set; }

    public string? IdUnidad { get; set; }

    public string? IdRemolque1 { get; set; }

    public string? IdDolly { get; set; }

    public string? IdRemolque2 { get; set; }

    public string? Observaciones { get; set; }

    public string? IdLinea1 { get; set; }

    public string? IdLinea2 { get; set; }

    public string? IdLineatr { get; set; }

    public int? TipoViaje { get; set; }

    public string? IdIngreso { get; set; }

    public string? NombreOp { get; set; }

    public string? NumGuia { get; set; }

    public string Tipo { get; set; } = null!;

    public string? ViajeInifin { get; set; }

    public string? StatusRem1 { get; set; }

    public string? StatusRem2 { get; set; }

    public string? TipoIe { get; set; }

    public string? DocRemision { get; set; }

    public string? DocPedimento { get; set; }

    public string? DocSobres { get; set; }

    public int? IdStatusTractor { get; set; }

    public string? DocFianza { get; set; }

    public string? DocOrdSalida { get; set; }

    public string? DocTalon { get; set; }

    public int? IdPedido { get; set; }

    public int? IdAreaviaje { get; set; }

    public string? MedidaLE { get; set; }

    public int? MedidaL { get; set; }

    public int? NoViaje { get; set; }

    public int? MedidaW { get; set; }

    public int? MedidaH { get; set; }

    public int? AmarreC { get; set; }

    public int? AmarreG { get; set; }

    public int? AmarreB { get; set; }

    public int? AmarreW { get; set; }

    public int? AmarreL { get; set; }

    public int? DocValija { get; set; }

    public int? IdFianza { get; set; }

    public int IdRegistro { get; set; }

    public int? IdAreapedido { get; set; }

    public decimal Niveltanque { get; set; }

    public int IdReviso { get; set; }

    public int Thermopower { get; set; }

    public string Origendoc { get; set; } = null!;

    public string? Origenidarea { get; set; }

    public string? Origenfolio { get; set; }

    public string? IdUnidadext { get; set; }

    public string? IdLineaext { get; set; }

    public decimal? Thermotemp { get; set; }

    public decimal? Thermotemppedido { get; set; }

    public decimal HrsTrabajadas { get; set; }

    public decimal HrsTotal { get; set; }

    public int IdTipocarga { get; set; }

    public int IdPedidopk { get; set; }

    public string? NumPedido { get; set; }

    public int IdTipoOperacion { get; set; }

    public int IdCompania { get; set; }

    public int LocalForaneo { get; set; }

    public string IntercambioRem1 { get; set; } = null!;

    public string IntercambioRem2 { get; set; } = null!;

    public string Sellos { get; set; } = null!;

    public int IdSeccion { get; set; }

    public int IdCajon { get; set; }

    public int IdCajonrem1 { get; set; }

    public int IdCajonrem2 { get; set; }

    public string DanosReportados { get; set; } = null!;

    public DateTime? RevisionAa { get; set; }

    public DateTime? FechaReparacionDanos { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public string? TipoRendThermo { get; set; }

    public decimal? Temperatura { get; set; }

    public decimal? LtsDiesel { get; set; }

    public decimal? HrsMotor { get; set; }

    public int? IdRegistroRelacion { get; set; }

    public int? KmsUnidad { get; set; }

    public virtual ICollection<DespDañosRemolque> DespDañosRemolques { get; set; } = new List<DespDañosRemolque>();

    public virtual ICollection<DespRegistroEntsalAdicionale> DespRegistroEntsalAdicionales { get; set; } = new List<DespRegistroEntsalAdicionale>();

    public virtual ICollection<DespRemolquesHistoriastatus> DespRemolquesHistoriastatuses { get; set; } = new List<DespRemolquesHistoriastatus>();

    public virtual DespContenedore IdContenedor1Navigation { get; set; } = null!;

    public virtual DespContenedore IdContenedor1bNavigation { get; set; } = null!;

    public virtual DespContenedore IdContenedor2Navigation { get; set; } = null!;

    public virtual DespContenedore IdContenedor2bNavigation { get; set; } = null!;

    public virtual DespPedido IdPedidopkNavigation { get; set; } = null!;

    public virtual DespTipooperacion IdTipoOperacionNavigation { get; set; } = null!;

    public virtual DespTipocarga IdTipocargaNavigation { get; set; } = null!;
}
