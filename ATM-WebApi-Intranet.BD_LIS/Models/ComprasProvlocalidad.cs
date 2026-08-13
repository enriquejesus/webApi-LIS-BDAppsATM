using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasProvlocalidad
{
    public int IdProveedor { get; set; }

    public int IdLocalidad { get; set; }

    public string? Calle { get; set; }

    public string? Interior { get; set; }

    public string? Exterior { get; set; }

    public string? Colonia { get; set; }

    public string? Ciudad { get; set; }

    public string? Estado { get; set; }

    public int? Cp { get; set; }

    public string? Telefono1 { get; set; }

    public string? Telefono2 { get; set; }

    public string? Telefono3 { get; set; }

    public string? Fax1 { get; set; }

    public string? Fax2 { get; set; }

    public string? Web { get; set; }

    public string? EMail { get; set; }

    public int? Plazo { get; set; }

    public int? Flete { get; set; }

    public string? Contacto { get; set; }

    public int? IdCondpago { get; set; }

    public decimal? Descuento { get; set; }

    public decimal? LimiteCredito { get; set; }

    public int? IdTipoMoneda { get; set; }

    public int? FactorIva { get; set; }

    public int? IdIva { get; set; }

    public int? IdRetencion { get; set; }

    public int? FactorRetencion { get; set; }

    public int? IdPais { get; set; }

    public virtual ICollection<ComprasProvinsumo> ComprasProvinsumos { get; set; } = new List<ComprasProvinsumo>();

    public virtual ComprasLocalidad IdLocalidadNavigation { get; set; } = null!;

    public virtual GeneralPai? IdPaisNavigation { get; set; }

    public virtual ComprasProveedor IdProveedorNavigation { get; set; } = null!;
}
