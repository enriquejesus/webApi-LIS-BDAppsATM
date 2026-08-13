using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosCartaInstruccione
{
    public int IdArea { get; set; }

    public int IdCarta { get; set; }

    public string CartaPorte { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public DateTime? FechaIngreso { get; set; }

    public DateTime? FechaModifico { get; set; }

    public string? IdIngreso { get; set; }

    public string? IdModifico { get; set; }

    public string? TelefonoUs { get; set; }

    public string? IdRemolque { get; set; }

    public string? NoFactura { get; set; }

    public string? ServReq { get; set; }

    public int IdTercero { get; set; }

    public string? DirTercero { get; set; }

    public string? TelTercero { get; set; }

    public string? ContactoTercero { get; set; }

    public int IdRemitente { get; set; }

    public string? DirRemitente { get; set; }

    public string? Producto { get; set; }

    public string? ComentariosRem { get; set; }

    public DateTime? FRecoleccion { get; set; }

    public int IdDestinatario { get; set; }

    public string? DirDestinatario { get; set; }

    public string? ComentariosDest { get; set; }

    public DateTime? FEntrega { get; set; }

    public string? Paradas { get; set; }

    public int? CantParadas { get; set; }

    public int? IdEmpresa { get; set; }

    public string? TelEmpresa { get; set; }

    public string? ContactoEmpresa { get; set; }

    public int? IdTipoMoneda { get; set; }

    public decimal? MontoTipoCambio { get; set; }

    public decimal Tarifa { get; set; }

    public decimal TarifaTotal { get; set; }

    public string Comentarios { get; set; } = null!;

    public int? NoTransferencia { get; set; }

    public virtual ICollection<TercerosCartainstConcepto> TercerosCartainstConceptos { get; set; } = new List<TercerosCartainstConcepto>();

    public virtual ICollection<TercerosCartainstParada> TercerosCartainstParada { get; set; } = new List<TercerosCartainstParada>();
}
