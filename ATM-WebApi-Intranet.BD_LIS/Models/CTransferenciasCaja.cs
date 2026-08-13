using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CTransferenciasCaja
{
    public int IdTransferencia { get; set; }

    public int? TipoTransferencia { get; set; }

    public int? IdArea { get; set; }

    public int? CajaOrigen { get; set; }

    public int? CajaDestino { get; set; }

    public DateTime? FechaTransferencia { get; set; }

    public decimal? CantidadTransferencia { get; set; }

    public string? StatusTransferencia { get; set; }

    public string? Observaciones { get; set; }

    public int? OrigenTransferencia { get; set; }

    public int? RegresaTransferencia { get; set; }

    public decimal? MontoPagado { get; set; }

    public int? DestinoTransferencia { get; set; }

    public int? Operacion { get; set; }

    public int IdTipoMoneda { get; set; }

    public decimal MontoTipoCambio { get; set; }

    public string IdIngreso { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;
}
