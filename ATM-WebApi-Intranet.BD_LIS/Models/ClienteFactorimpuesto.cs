using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ClienteFactorimpuesto
{
    public int IdFactorimp { get; set; }

    public int IdCliente { get; set; }

    public decimal Factoriva { get; set; }

    public decimal Factorretencion { get; set; }

    public int Opcioncalcretencion { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public DateTime FechaModificacion { get; set; }

    public string IdModifico { get; set; } = null!;

    public int IdIva { get; set; }

    public int IdRetencion { get; set; }

    public virtual Cliente IdClienteNavigation { get; set; } = null!;
}
