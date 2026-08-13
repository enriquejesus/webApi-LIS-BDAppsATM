using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VDespUnidade
{
    public string IdUnidad { get; set; } = null!;

    public string DescMarca { get; set; } = null!;

    public string DescTipo { get; set; } = null!;

    public string Posicion { get; set; } = null!;

    public string? Mctnumber { get; set; }

    public DateTime? Posdate { get; set; }

    public int? Colorr { get; set; }

    public int? Colorg { get; set; }

    public int? Colorb { get; set; }

    public string? Personal { get; set; }

    public int? IdOperador { get; set; }

    public string? Status { get; set; }

    public string Nombre { get; set; } = null!;

    public string IdLinea { get; set; } = null!;

    public string? Tipo { get; set; }

    public string? StatusAltaBaja { get; set; }

    public string? Placas { get; set; }

    public string? Observaciones { get; set; }

    public DateTime? FechaEstatus { get; set; }

    public DateTime? FEntradaPatio { get; set; }

    public int? IdStatusRem { get; set; }

    public int UltimoIdDestinatario { get; set; }

    public int IdPlazadestino { get; set; }

    public DateTime? FechaDisponible { get; set; }

    public int UltimoIdAreaViaje { get; set; }

    public int UltimoNoViaje { get; set; }

    public string? RemDollyAmer { get; set; }

    public int UltimoIdAreapedido { get; set; }

    public int UltimoIdPedido { get; set; }

    public int OrigenStatus { get; set; }

    public string Cargadovacio { get; set; } = null!;

    public int IdEstacion { get; set; }

    public int UltimoIdPedidopk { get; set; }

    public int LocalForaneo { get; set; }

    public int IdMovimiento { get; set; }

    public int Modulo { get; set; }

    public int IdTipoUnidad { get; set; }

    public int? IdTipoMotor { get; set; }

    public int IdStatusRem2 { get; set; }
}
