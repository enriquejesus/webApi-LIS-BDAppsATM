using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class FormatoElectronico
{
    public int IdFormato { get; set; }

    public int Documento { get; set; }

    public string Estandar { get; set; } = null!;

    public string Archivo { get; set; } = null!;

    public int OrigenDatos { get; set; }

    public int TipoCadena { get; set; }

    public int Nodoobsxml { get; set; }

    public int Obsxconcepto { get; set; }

    public int TextXprod { get; set; }

    public string? DescFormato { get; set; }

    public int IdCompania { get; set; }

    public int? IdTemplate { get; set; }

    public int? TemplateSegundoPdf { get; set; }

    public string? SufijoSegundoPdf { get; set; }

    public virtual FormatoElectronicoDocumento DocumentoNavigation { get; set; } = null!;

    public virtual ICollection<FormatoElectronicoRelacionCliente> FormatoElectronicoRelacionClientes { get; set; } = new List<FormatoElectronicoRelacionCliente>();
}
