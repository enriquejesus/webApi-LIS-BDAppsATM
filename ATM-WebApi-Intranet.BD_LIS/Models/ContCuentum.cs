using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContCuentum
{
    public int IdCuenta { get; set; }

    public int IdCuentapadre { get; set; }

    public int IdRango { get; set; }

    public int IdConfigcuenta { get; set; }

    public int Nivel { get; set; }

    public int AlcanceNivel { get; set; }

    public int Natcuenta { get; set; }

    public string Segmento1 { get; set; } = null!;

    public string Segmento2 { get; set; } = null!;

    public string Segmento3 { get; set; } = null!;

    public string Segmento4 { get; set; } = null!;

    public string Segmento5 { get; set; } = null!;

    public string Segmento6 { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string Observaciones { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime? FechaActivacion { get; set; }

    public DateTime? FechaInactivacion { get; set; }

    public string Escuentamayor { get; set; } = null!;

    public string EstatusCuenta { get; set; } = null!;

    public string Esnivelhoja { get; set; } = null!;

    public int TipoCentroCosto { get; set; }

    public int IdCentrocostoClase { get; set; }

    public string NumCuentaFormat { get; set; } = null!;

    public int? IdSucursal { get; set; }

    public int TipoImpuesto { get; set; }

    public int Relacionfiscal { get; set; }

    public int IdAgrupador { get; set; }

    public int NivelSat { get; set; }

    public virtual ICollection<BancoChequeDetalle> BancoChequeDetalles { get; set; } = new List<BancoChequeDetalle>();

    public virtual ICollection<CAsientosGtosv> CAsientosGtosvs { get; set; } = new List<CAsientosGtosv>();

    public virtual ICollection<CCaja> CCajas { get; set; } = new List<CCaja>();

    public virtual ICollection<ContConceptoCxP> ContConceptoCxPs { get; set; } = new List<ContConceptoCxP>();

    public virtual ICollection<ContConceptobanco> ContConceptobancos { get; set; } = new List<ContConceptobanco>();

    public virtual ICollection<ContConceptoing> ContConceptoings { get; set; } = new List<ContConceptoing>();

    public virtual ICollection<ContConceptoliq> ContConceptoliqs { get; set; } = new List<ContConceptoliq>();

    public virtual ICollection<ContConfigReportesGruposDet> ContConfigReportesGruposDets { get; set; } = new List<ContConfigReportesGruposDet>();

    public virtual ICollection<ContCtasbancaria> ContCtasbancaria { get; set; } = new List<ContCtasbancaria>();

    public virtual ICollection<ContCtasdefault> ContCtasdefaults { get; set; } = new List<ContCtasdefault>();

    public virtual ICollection<ContCtasiva> ContCtasivas { get; set; } = new List<ContCtasiva>();

    public virtual ICollection<ContCtasretencione> ContCtasretenciones { get; set; } = new List<ContCtasretencione>();

    public virtual ICollection<ContCuentaEmpresa> ContCuentaEmpresas { get; set; } = new List<ContCuentaEmpresa>();

    public virtual ICollection<ContCuentafiscalfinanciera> ContCuentafiscalfinancieraIdCuentafinancieraNavigations { get; set; } = new List<ContCuentafiscalfinanciera>();

    public virtual ICollection<ContCuentafiscalfinanciera> ContCuentafiscalfinancieraIdCuentafiscalNavigations { get; set; } = new List<ContCuentafiscalfinanciera>();

    public virtual ICollection<ContPolizaSeriesdet> ContPolizaSeriesdets { get; set; } = new List<ContPolizaSeriesdet>();

    public virtual ICollection<ContPolizadet> ContPolizadets { get; set; } = new List<ContPolizadet>();

    public virtual ICollection<ContPresupuesto> ContPresupuestos { get; set; } = new List<ContPresupuesto>();

    public virtual ICollection<ContPresupuestosCentrocosto> ContPresupuestosCentrocostos { get; set; } = new List<ContPresupuestosCentrocosto>();

    public virtual ICollection<DwFiscal> DwFiscals { get; set; } = new List<DwFiscal>();

    public virtual ContCentrocostoClase IdCentrocostoClaseNavigation { get; set; } = null!;

    public virtual ContConfigcuentum IdConfigcuentaNavigation { get; set; } = null!;

    public virtual ContCuentum IdCuentapadreNavigation { get; set; } = null!;

    public virtual ContRangoCuentum IdRangoNavigation { get; set; } = null!;

    public virtual ContSucursal? IdSucursalNavigation { get; set; }

    public virtual ICollection<ContCuentum> InverseIdCuentapadreNavigation { get; set; } = new List<ContCuentum>();

    public virtual ICollection<TraficoBanco> TraficoBancos { get; set; } = new List<TraficoBanco>();

    public virtual ICollection<ContCuentum> IdCuentahijos { get; set; } = new List<ContCuentum>();

    public virtual ICollection<ContCuentum> IdCuentapadres { get; set; } = new List<ContCuentum>();
}
