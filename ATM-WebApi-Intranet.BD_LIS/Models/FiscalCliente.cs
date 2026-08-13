using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class FiscalCliente
{
    public int IdCliente { get; set; }

    public string? Nombre { get; set; }

    public string? APaterno { get; set; }

    public string? AMaterno { get; set; }

    public string? Curp { get; set; }

    public int? ClaveCliente { get; set; }

    public string? Calle { get; set; }

    public string? Numero { get; set; }

    public string? Colonia { get; set; }

    public string? Municipio { get; set; }

    public string? CodigoPostal { get; set; }

    public string? Localidad { get; set; }

    public int? ClaveEdo { get; set; }

    public int? TipoCliente { get; set; }

    public string ValidaDatos { get; set; } = null!;

    public string? Email { get; set; }

    public string? Cp { get; set; }

    public int IdMetodoPago { get; set; }

    public string? NoCuenta { get; set; }

    public string? NumeroInterior { get; set; }

    public bool TomarDescripcionEstado { get; set; }

    public bool AgregarNumcta { get; set; }

    public bool QuitarRet { get; set; }

    public int? IdPais { get; set; }

    public string? RegistroFiscal { get; set; }

    public int? IdFormaPago { get; set; }

    public int? ObservacionXml { get; set; }

    public string? EmailCompPagos { get; set; }

    public string? FormaPago { get; set; }

    public string? Referencia { get; set; }

    public int? IdRegimenFiscal { get; set; }

    public string? MensajeCompPagos { get; set; }

    public virtual SatMetodoPago? IdFormaPagoNavigation { get; set; }

    public virtual SatRegimenFiscal? IdRegimenFiscalNavigation { get; set; }
}
