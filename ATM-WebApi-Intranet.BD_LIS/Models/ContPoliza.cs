using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContPoliza
{
    public int IdPoliza { get; set; }

    public int IdModulo { get; set; }

    public int IdTipoPoliza { get; set; }

    public string IdentificadorPoliza { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public DateTime FechaIngreso { get; set; }

    public int Estatus { get; set; }

    public string IdIngreso { get; set; } = null!;

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public int Periodo { get; set; }

    public string MotivoCancelacion { get; set; } = null!;

    public string ConsecutivoInterfase { get; set; } = null!;

    public string ConsolidarDetalle { get; set; } = null!;

    public int IdArea { get; set; }

    public int IdConfigcuenta { get; set; }

    public decimal TotalCargo { get; set; }

    public decimal TotalAbono { get; set; }

    public int IdFuncionmodulo { get; set; }

    public string Essaldoinicial { get; set; } = null!;

    public int IdPolizaserie { get; set; }

    public int? TipoContabilidad { get; set; }

    public int? Consec { get; set; }

    public int? Idmovfiscal { get; set; }

    public int? Generarfiscal { get; set; }

    public int? Generardolares { get; set; }

    public int IdCompania { get; set; }

    public int IdCompaniaOp { get; set; }

    public virtual ContPolizaAlmacen? ContPolizaAlmacen { get; set; }

    public virtual ICollection<ContPolizadet> ContPolizadets { get; set; } = new List<ContPolizadet>();

    public virtual ICollection<ContPolizafiscalfinanciera> ContPolizafiscalfinancieraIdPolizafinancieraNavigations { get; set; } = new List<ContPolizafiscalfinanciera>();

    public virtual ICollection<ContPolizafiscalfinanciera> ContPolizafiscalfinancieraIdPolizafiscalNavigations { get; set; } = new List<ContPolizafiscalfinanciera>();

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual ContConfigcuentum IdConfigcuentaNavigation { get; set; } = null!;

    public virtual ContModulo IdModuloNavigation { get; set; } = null!;

    public virtual ContPolizaSeries IdPolizaserieNavigation { get; set; } = null!;
}
