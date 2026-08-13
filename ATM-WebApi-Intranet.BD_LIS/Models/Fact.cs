using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Fact
{
    public string NumGuia { get; set; } = null!;

    public int Status { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public int TipoDoc { get; set; }

    public int Accion { get; set; }

    public string CadenaSat1 { get; set; } = null!;

    public string? NoCarta { get; set; }

    public string StatusGuia { get; set; } = null!;

    public DateTime? FechaPago { get; set; }

    public int IdCliente { get; set; }

    public string Nombre { get; set; } = null!;

    public int? DiasCredito { get; set; }

    public decimal MontoNcargo { get; set; }

    public decimal MontoPago { get; set; }

    public decimal Subtotal { get; set; }

    public decimal Flete { get; set; }

    public decimal Seguro { get; set; }

    public decimal Maniobras { get; set; }

    public decimal Autopistas { get; set; }

    public decimal Otros { get; set; }

    public decimal IvaGuia { get; set; }

    public string? IdUnidad { get; set; }

    public string? MotivoCancelacion { get; set; }

    public decimal MontoNcredito { get; set; }

    public decimal MontoRetencion { get; set; }

    public string? StatusPago { get; set; }

    public string? ControlPago { get; set; }

    public decimal MontoIvancredito { get; set; }

    public decimal MontoIvancargo { get; set; }

    public int NoViaje { get; set; }

    public int KmsGuia { get; set; }

    public string? IdRemolque1 { get; set; }

    public string? IdRemolque2 { get; set; }

    public int Consecutivo { get; set; }

    public decimal Peso { get; set; }
}
