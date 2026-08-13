using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Transferencium
{
    public int IdTransferencia { get; set; }

    public string NumTransferencia { get; set; } = null!;

    public int StatusTransferencia { get; set; }

    public int AreaOrigen { get; set; }

    public int AreaDestino { get; set; }

    public DateTime FechaEnvio { get; set; }

    public DateTime? FechaRecepcion { get; set; }

    public int TipoTransferencia { get; set; }

    public string NombreRecibe { get; set; } = null!;

    public string NombreEnvia { get; set; } = null!;

    public string? Observaciones { get; set; }

    public int ModuloOrigen { get; set; }

    public int ModuloDestino { get; set; }

    public decimal MontoTransferencia { get; set; }

    public int? IdMovimiento { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public int IdTipoMoneda { get; set; }

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;

    public virtual ComprasTipoMonedum IdTipoMonedaNavigation { get; set; } = null!;

    public virtual ICollection<TransferenciaDetalle> TransferenciaDetalles { get; set; } = new List<TransferenciaDetalle>();
}
