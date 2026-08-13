using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContMovPolizaRegiman
{
    public int IdPoliza { get; set; }

    public int? IdArea { get; set; }

    public int? IdAlmacen { get; set; }

    public int? IdModulo { get; set; }

    public int? IdTipoPoliza { get; set; }

    public string? IdentificadorPoliza { get; set; }

    public string? Descripcion { get; set; }

    public DateTime Fecha { get; set; }

    public DateTime? FechaModif { get; set; }

    public string? IdUsuario { get; set; }

    public string? IdUsuarioModif { get; set; }

    public string? Periodo { get; set; }

    public string? MotivoCancelacion { get; set; }

    public int? Estatus { get; set; }

    public int? IdPolizaorigen { get; set; }

    public string? IdentificadorPolizaorigen { get; set; }

    public decimal? MontoPagare { get; set; }

    public decimal? MontoDescuento { get; set; }

    public decimal? MontoIva { get; set; }

    public decimal? MontoRetencion { get; set; }

    public virtual ICollection<ContMovPolizaRegimenDet> ContMovPolizaRegimenDets { get; set; } = new List<ContMovPolizaRegimenDet>();
}
