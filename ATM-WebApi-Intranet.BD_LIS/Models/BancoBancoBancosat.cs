using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoBancoBancosat
{
    public int IdBancosat { get; set; }

    public string ClaveSat { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string RazonSocial { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public string CveBanco { get; set; } = null!;

    public string? RfcBancoSat { get; set; }

    public virtual ICollection<BancoBancoBancosatLayoutdet> BancoBancoBancosatLayoutdets { get; set; } = new List<BancoBancoBancosatLayoutdet>();

    public virtual ICollection<BancoConfigarchivo> BancoConfigarchivos { get; set; } = new List<BancoConfigarchivo>();

    public virtual ICollection<BancoLayout> BancoLayouts { get; set; } = new List<BancoLayout>();

    public virtual ICollection<RhoSolicitudPago> RhoSolicitudPagos { get; set; } = new List<RhoSolicitudPago>();

    public virtual ICollection<TraficoBanco> TraficoBancos { get; set; } = new List<TraficoBanco>();
}
