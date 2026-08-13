using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContMovPolizaCaratula
{
    public int IdPoliza { get; set; }

    public string? Area { get; set; }

    public string? Almacen { get; set; }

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

    public string ManejaDeptos { get; set; } = null!;

    public virtual ICollection<ContMovPolizaCaratulaDet> ContMovPolizaCaratulaDets { get; set; } = new List<ContMovPolizaCaratulaDet>();
}
