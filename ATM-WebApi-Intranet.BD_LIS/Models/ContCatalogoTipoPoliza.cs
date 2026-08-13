using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContCatalogoTipoPoliza
{
    public int IdTipoPoliza { get; set; }

    public string? Descripcion { get; set; }

    public int ConsecMes1 { get; set; }

    public int ConsecMes2 { get; set; }

    public int ConsecMes3 { get; set; }

    public int ConsecMes4 { get; set; }

    public int ConsecMes5 { get; set; }

    public int ConsecMes6 { get; set; }

    public int ConsecMes7 { get; set; }

    public int ConsecMes8 { get; set; }

    public int ConsecMes9 { get; set; }

    public int ConsecMes10 { get; set; }

    public int ConsecMes11 { get; set; }

    public int ConsecMes12 { get; set; }

    public string? DescCorta { get; set; }

    public int ConsecMes13 { get; set; }

    public string EstatusTipoPoliza { get; set; } = null!;

    public string? DescCortaDlls { get; set; }

    public string? DescripcionDlls { get; set; }

    public virtual ICollection<ContCatalogoModFuncione> ContCatalogoModFunciones { get; set; } = new List<ContCatalogoModFuncione>();
}
