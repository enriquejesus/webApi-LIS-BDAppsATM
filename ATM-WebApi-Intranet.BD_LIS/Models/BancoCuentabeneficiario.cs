using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoCuentabeneficiario
{
    public int IdCuenta { get; set; }

    public string NumCuenta { get; set; } = null!;

    public string? DescCuenta { get; set; }

    public string? Titular { get; set; }

    public string? DireccionBeneficiario { get; set; }

    public string? PaisBeneficiario { get; set; }

    public string? TelefonoBeneficiario { get; set; }

    public int IdSucursalbanco { get; set; }

    public int IdProveedor { get; set; }

    public int IdTipoMoneda { get; set; }

    public string StatusCuenta { get; set; } = null!;

    public string? Referencia { get; set; }

    public string? Conceptocie { get; set; }

    public int Esconveniocie { get; set; }

    public string? Email { get; set; }

    public string? Claveidbancario { get; set; }

    public string? Rfc { get; set; }

    public string? TipoCuenta { get; set; }

    public string? NumBanxico { get; set; }

    public int? IdInstitucionBancaria { get; set; }

    public int? IdPlazabanxico { get; set; }

    public string NumsucInterb { get; set; } = null!;

    public string? ClabeInterbancaria { get; set; }

    public string ClaveId { get; set; } = null!;

    public virtual ICollection<BancoChequeTransfdet> BancoChequeTransfdets { get; set; } = new List<BancoChequeTransfdet>();

    public virtual BancoPlazabanxico? IdPlazabanxicoNavigation { get; set; }

    public virtual BancoSucursalbanco IdSucursalbancoNavigation { get; set; } = null!;

    public virtual BancoCuentaTipocuentum? TipoCuentaNavigation { get; set; }
}
