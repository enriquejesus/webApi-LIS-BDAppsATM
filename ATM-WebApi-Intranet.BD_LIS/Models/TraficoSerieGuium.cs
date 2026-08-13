using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoSerieGuium
{
    public int IdArea { get; set; }

    public int IdSerieguia { get; set; }

    public int IdPlaza { get; set; }

    public int TipoDoc { get; set; }

    public string NumSerie { get; set; } = null!;

    public int ConsecSerieguia { get; set; }

    public string? FormatoSerie { get; set; }

    public string? Consecutivo { get; set; }

    public int TipoFacturacion { get; set; }

    public string FormatoLibre { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int IdCompania { get; set; }

    public int? TipoFlete { get; set; }

    public string? Cp { get; set; }

    public string Visible { get; set; } = null!;

    public string Circuito { get; set; } = null!;

    public int CpComplemento { get; set; }

    public int? PreFactura { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public int VersionXml { get; set; }

    public int DifHorario { get; set; }

    public int? VersionCcp { get; set; }

    public int? IdSucursal { get; set; }

    public int VersionComplemento { get; set; }

    public virtual ICollection<ConsArea> ConsAreas { get; set; } = new List<ConsArea>();

    public virtual ICollection<ConsFacturaimpresion> ConsFacturaimpresions { get; set; } = new List<ConsFacturaimpresion>();

    public virtual ICollection<ConsFactura> ConsFacturas { get; set; } = new List<ConsFactura>();

    public virtual DespFacturaimpresion? DespFacturaimpresion { get; set; }

    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual Companium IdCompaniaNavigation { get; set; } = null!;

    public virtual TraficoPlaza IdPlazaNavigation { get; set; } = null!;

    public virtual ICollection<TraficoClienteImportacionxml> TraficoClienteImportacionxmls { get; set; } = new List<TraficoClienteImportacionxml>();

    public virtual ICollection<TraficoConveniosRelacion> TraficoConveniosRelacions { get; set; } = new List<TraficoConveniosRelacion>();

    public virtual ICollection<TraficoGuium> TraficoGuia { get; set; } = new List<TraficoGuium>();

    public virtual SatVersionCfdi VersionXmlNavigation { get; set; } = null!;
}
