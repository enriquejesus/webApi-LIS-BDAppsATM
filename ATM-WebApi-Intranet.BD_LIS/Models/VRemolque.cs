using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VRemolque
{
    public int? NoLlantas { get; set; }

    public int? LineaId { get; set; }

    public string IdLinea { get; set; } = null!;

    public string IdUnidad { get; set; } = null!;

    public int? NoEjes { get; set; }

    public string? StatusUnidad { get; set; }

    public int IdTipoUnidad { get; set; }

    public string Cargadovacio { get; set; } = null!;

    public int UltimoIdDestinatario { get; set; }

    public int UltimoIdAreaViaje { get; set; }

    public int UltimoNoViaje { get; set; }

    public int UltimoIdPlazaDestino { get; set; }

    public int UltimoIdAreapedido { get; set; }

    public int UltimoIdPedido { get; set; }

    public int IdEstacion { get; set; }

    public DateTime? FEntradaPatio { get; set; }

    public DateTime? FechaEstatus { get; set; }

    public int? IdStatus { get; set; }

    public int? TipoUnidad { get; set; }

    public string? EnPatio { get; set; }

    public string? Placas { get; set; }

    public int IdMarca { get; set; }

    public string? Tipo { get; set; }
}
