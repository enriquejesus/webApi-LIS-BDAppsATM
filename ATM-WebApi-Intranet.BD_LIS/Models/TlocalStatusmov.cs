using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalStatusmov
{
    public int IdStatus { get; set; }

    public string DescStatus { get; set; } = null!;

    public virtual ICollection<TlocalBitacoramov> TlocalBitacoramovs { get; set; } = new List<TlocalBitacoramov>();

    public virtual ICollection<TlocalMovimiento> TlocalMovimientos { get; set; } = new List<TlocalMovimiento>();

    public virtual ICollection<TlocalTiposegdet> TlocalTiposegdets { get; set; } = new List<TlocalTiposegdet>();
}
