using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SerieFolio
{
    public int IdSeriefolio { get; set; }

    public int IdSerieGuia { get; set; }

    public int NoAprobacion { get; set; }

    public int AnoAprobacion { get; set; }

    public int Minimo { get; set; }

    public int Maximo { get; set; }

    public int TipoDoc { get; set; }

    public string NoCertificado { get; set; } = null!;

    public virtual SerieCertificado NoCertificadoNavigation { get; set; } = null!;
}
