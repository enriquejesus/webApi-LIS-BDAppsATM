using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsRecepcionpago
{
    public int IdReceppago { get; set; }

    public int IdFacturacons { get; set; }

    public decimal MontoPago { get; set; }

    public int TipoPago { get; set; }

    public string Referenciapago { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public int Statusreceppago { get; set; }

    public string IdUsuario { get; set; } = null!;

    public int IdTipoMoneda { get; set; }

    public int? IdTransferencia { get; set; }

    public int? IdAreaGuia { get; set; }

    public int? NoGuia { get; set; }

    public int? IdMovimiento { get; set; }

    public int IdSucursalrecepcion { get; set; }

    public virtual GeneralArea IdSucursalrecepcionNavigation { get; set; } = null!;
}
