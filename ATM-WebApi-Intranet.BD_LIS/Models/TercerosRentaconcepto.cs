using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosRentaconcepto
{
    public int IdRentaconcepto { get; set; }

    public string Nombre { get; set; } = null!;

    public decimal FctorIva { get; set; }

    public decimal FctorRetencion { get; set; }

    public int Um { get; set; }

    public int Tipo { get; set; }

    public virtual ICollection<TercerosRentacontratoRenglon> TercerosRentacontratoRenglons { get; set; } = new List<TercerosRentacontratoRenglon>();

    public virtual ICollection<TercerosRentactapagoRenlect> TercerosRentactapagoRenlects { get; set; } = new List<TercerosRentactapagoRenlect>();

    public virtual ICollection<TercerosRentactapagoRenotro> TercerosRentactapagoRenotros { get; set; } = new List<TercerosRentactapagoRenotro>();

    public virtual ICollection<TercerosRentadocRenglon> TercerosRentadocRenglons { get; set; } = new List<TercerosRentadocRenglon>();
}
