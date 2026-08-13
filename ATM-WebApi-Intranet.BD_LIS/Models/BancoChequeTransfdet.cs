using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoChequeTransfdet
{
    public int IdCheque { get; set; }

    public int IdConsecutivo { get; set; }

    public int? IdCuenta { get; set; }

    public string? NumCtaorigen { get; set; }

    public string? PlazaInterfaseorigen { get; set; }

    public string? NumBancoorigen { get; set; }

    public string? NombreBancoorigen { get; set; }

    public string? TitularOrigen { get; set; }

    public string? MonedaInterfaseorigen { get; set; }

    public int? IdCuentadest { get; set; }

    public string? NumCuentadest { get; set; }

    public string? PlazaInterfasedest { get; set; }

    public string? NumBancodest { get; set; }

    public string? NombreBancodest { get; set; }

    public string? DireccionBancodest { get; set; }

    public string? PaisBancodest { get; set; }

    public string? Instruccionesespeciales { get; set; }

    public string? TitularDest { get; set; }

    public string? DireccionTitulardest { get; set; }

    public string? PaisBeneficiario { get; set; }

    public string? MonedaInterfasedest { get; set; }

    public string? Referencia { get; set; }

    public string? NumSucursalorigen { get; set; }

    public string? NumSucursaldest { get; set; }

    public string? TelefonoBeneficiario { get; set; }

    public string? Conceptocie { get; set; }

    public int IdConfig { get; set; }

    public string? ClaveTipoOperacion { get; set; }

    public string? EgresoIngreso { get; set; }

    public string? DescripcionArchivo { get; set; }

    public string? InstruccionesParaOrd { get; set; }

    public string? DescripcionMovimiento { get; set; }

    public string? Descripcion { get; set; }

    public int IdBanco { get; set; }

    public string? NumNomina { get; set; }

    public virtual BancoChequeDetalle BancoChequeDetalle { get; set; } = null!;

    public virtual TraficoBanco IdBancoNavigation { get; set; } = null!;

    public virtual BancoConfigarchivo IdConfigNavigation { get; set; } = null!;

    public virtual BancoCuentabeneficiario? IdCuentaNavigation { get; set; }
}
