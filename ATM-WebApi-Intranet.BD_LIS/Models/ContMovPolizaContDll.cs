using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContMovPolizaContDll
{
    public int IdPoliza { get; set; }

    public int IdArea { get; set; }

    public int IdDeptoelaboro { get; set; }

    public int IdModulo { get; set; }

    public int IdTipoPoliza { get; set; }

    public string IdentificadorPoliza { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public DateTime FechaPoliza { get; set; }

    public int Estatus { get; set; }

    public string IdIngreso { get; set; } = null!;

    public string? IdIngresoModif { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public string Periodo { get; set; } = null!;

    public string? MotivoCancelacion { get; set; }

    public string? ConsecutivoInterfase { get; set; }

    public int IdPolizamn { get; set; }

    public decimal MontoTipoCambio { get; set; }

    public virtual ICollection<ContMovPolizaContDetDll> ContMovPolizaContDetDlls { get; set; } = new List<ContMovPolizaContDetDll>();

    public virtual ICollection<ContMovPolizaContable> ContMovPolizaContables { get; set; } = new List<ContMovPolizaContable>();

    public virtual ContMovPolizaContable IdPolizamnNavigation { get; set; } = null!;
}
