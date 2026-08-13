using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class FiscalProveedor
{
    public int IdProveedor { get; set; }

    public string? Nombre { get; set; }

    public string? APaterno { get; set; }

    public string? AMaterno { get; set; }

    public string? Curp { get; set; }

    public int? ClaveProveedor { get; set; }

    public string? Calle { get; set; }

    public string? Numero { get; set; }

    public string? Colonia { get; set; }

    public string? Municipio { get; set; }

    public int? CodigoPostal { get; set; }

    public string? Localidad { get; set; }

    public int? ClaveEdo { get; set; }

    public string? Telefono { get; set; }

    public int? TipoProveedor { get; set; }

    public string? IdFiscal { get; set; }

    public string? Nacionalidad { get; set; }

    public string? ClavePais { get; set; }
}
