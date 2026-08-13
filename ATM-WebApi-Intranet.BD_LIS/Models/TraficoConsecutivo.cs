using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoConsecutivo
{
    public int ConsecutivoPoliza { get; set; }

    public int ConsecDeposito { get; set; }

    public int ConsecMovimiento { get; set; }

    public int ConsecCredito { get; set; }

    public int ConsecCargo { get; set; }

    public int ConsecPago { get; set; }

    public int ConsecTercero { get; set; }

    public int ConsecSolicitudCheque { get; set; }

    public int ConsecPagoACarta { get; set; }

    public int ConsecComb { get; set; }

    public int ConsecutivoCombustible { get; set; }

    public int ConsecutivoCasetafact { get; set; }

    public int ConsecIdconfirmacion { get; set; }

    public int ConsecFaltante { get; set; }

    public DateTime? FechaSistema { get; set; }

    public DateTime? FechaUltCliente { get; set; }

    public string? Leyendaliq { get; set; }
}
