using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SatTipoRelacionCfdi
{
    public int IdTipoRelacion { get; set; }

    public string ClaveTipoRelacion { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public bool Cartaporte { get; set; }

    public bool Guia { get; set; }

    public bool Prefactura { get; set; }

    public bool Factura { get; set; }

    public bool Liquidacion { get; set; }

    public bool Pago { get; set; }

    public bool Notacredito { get; set; }

    public bool Notacargo { get; set; }

    public string Estatus { get; set; } = null!;

    public virtual ICollection<ConsFacturaCfdiRelacionado> ConsFacturaCfdiRelacionados { get; set; } = new List<ConsFacturaCfdiRelacionado>();

    public virtual ICollection<GeneralCfdiRelacionado> GeneralCfdiRelacionados { get; set; } = new List<GeneralCfdiRelacionado>();
}
