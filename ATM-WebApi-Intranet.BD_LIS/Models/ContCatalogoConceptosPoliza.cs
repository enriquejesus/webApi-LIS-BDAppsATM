using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContCatalogoConceptosPoliza
{
    public int IdConcepto { get; set; }

    public string DescripcionConcepto { get; set; } = null!;

    public string DescripcionCorta { get; set; } = null!;

    public string Status { get; set; } = null!;
}
