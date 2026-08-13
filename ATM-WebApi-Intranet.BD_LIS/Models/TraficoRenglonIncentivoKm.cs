using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRenglonIncentivoKm
{
    public int IdArea { get; set; }

    public int IdIncentivoKms { get; set; }

    public int IdTipoUnidad { get; set; }

    public virtual TraficoIncentivoKm TraficoIncentivoKm { get; set; } = null!;
}
