using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ValesConciliacion
{
    public int IdArea { get; set; }

    public int IdConciliacion { get; set; }

    public DateTime FechaConciliacion { get; set; }

    public DateTime? FechaCancelacion { get; set; }

    public int IdProveedor { get; set; }

    public int CantVales { get; set; }

    public int CantTickets { get; set; }

    public decimal LtsCombustible { get; set; }

    public decimal Subtotal { get; set; }

    public decimal MontoIva { get; set; }

    public decimal MontoIeps { get; set; }

    public decimal Importe { get; set; }

    public string StatusConciliacion { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public virtual ICollection<TraficoCombustibleTicket> TraficoCombustibleTickets { get; set; } = new List<TraficoCombustibleTicket>();

    public virtual ICollection<TraficoCombustible> TraficoCombustibles { get; set; } = new List<TraficoCombustible>();
}
