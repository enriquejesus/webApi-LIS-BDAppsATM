using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SerieCertificado
{
    public string NoCertificado { get; set; } = null!;

    public string Serie { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime FechaInicial { get; set; }

    public DateTime FechaFinal { get; set; }

    public int IdClienteEmisor { get; set; }

    public string UserBuzone { get; set; } = null!;

    public string PasswordBuzone { get; set; } = null!;

    public string FiletypeBuzone { get; set; } = null!;

    public string? UserBuzoneCancel { get; set; }

    public string? PasswordBuzoneCancel { get; set; }

    public int? NumActivacion { get; set; }

    public int? IdEmpresa { get; set; }

    public virtual ICollection<SerieFolio> SerieFolios { get; set; } = new List<SerieFolio>();
}
