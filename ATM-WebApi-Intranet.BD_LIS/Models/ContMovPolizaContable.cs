using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContMovPolizaContable
{
    public int IdPoliza { get; set; }

    public string Area { get; set; } = null!;

    public string Almacen { get; set; } = null!;

    public int? IdModulo { get; set; }

    public int? IdTipoPoliza { get; set; }

    public string? IdentificadorPoliza { get; set; }

    public string? Descripcion { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public DateTime? FechaCaptura { get; set; }

    public int? Estatus { get; set; }

    public string? IdUsuarioAlta { get; set; }

    public string? IdUsuarioModif { get; set; }

    public DateTime? FechaModif { get; set; }

    public string? Periodo { get; set; }

    public string? MotivoCancelacion { get; set; }

    public string? ConsecutivoInterfase { get; set; }

    public string? ConsolidarDetalle { get; set; }

    public int? IdPolizaregimen { get; set; }

    public int? AfectaFiscal { get; set; }

    public int IdPolizadlls { get; set; }

    public int? AfectaDlls { get; set; }

    public int? IdChequepago { get; set; }

    public virtual ICollection<ContMovPolizaContDll> ContMovPolizaContDlls { get; set; } = new List<ContMovPolizaContDll>();

    public virtual ICollection<ContMovPolizaContableDet> ContMovPolizaContableDets { get; set; } = new List<ContMovPolizaContableDet>();

    public virtual ContMovPolizaContDll IdPolizadllsNavigation { get; set; } = null!;
}
