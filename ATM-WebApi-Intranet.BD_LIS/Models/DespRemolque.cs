using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespRemolque
{
    public string IdLinea { get; set; } = null!;

    public string IdRemolque { get; set; } = null!;

    public int IdMarca { get; set; }

    public int IdTipo { get; set; }

    public int Modelo { get; set; }

    public string NoSerie { get; set; } = null!;

    public string NoPlacas { get; set; } = null!;

    public DateTime? FRecibo { get; set; }

    public int IdStatus { get; set; }

    public DateTime? FStatus { get; set; }

    public int DiasStatus { get; set; }

    public string Imp { get; set; } = null!;

    public string Exp { get; set; } = null!;

    public string? IdTractor1 { get; set; }

    public int? IdClienteImp { get; set; }

    public int? IdDestino { get; set; }

    public DateTime? FSalida1 { get; set; }

    public DateTime? FEntrega { get; set; }

    public DateTime? FDisponible { get; set; }

    public DateTime? FCarga { get; set; }

    public DateTime? FSalida2 { get; set; }

    public string? IdTractor2 { get; set; }

    public int? IdClienteExp { get; set; }

    public int? IdOrigen { get; set; }

    public DateTime? FLlegada { get; set; }

    public DateTime? FCruce { get; set; }

    public int? TotalDias { get; set; }

    public int? IdAgadImp { get; set; }

    public int? IdAgadExp { get; set; }

    public string? Marca { get; set; }

    public string? Tipo { get; set; }

    public int? IdFianza { get; set; }

    public string? NumFianzas { get; set; }

    public DateTime? FEntradaPatio { get; set; }

    public string? EnPatio { get; set; }

    public DateTime? FCargada { get; set; }

    public string? Observaciones { get; set; }

    public int? IdBodegaDes { get; set; }

    public DateTime? FOtrosPatios { get; set; }

    public string? Status { get; set; }

    public string? Dom { get; set; }

    public DateTime? FRecepnlr { get; set; }

    public DateTime? FDescargando { get; set; }

    public int? IdPlazaDisp { get; set; }

    public DateTime? FCargaProg { get; set; }

    public DateTime? FDespachar { get; set; }

    public DateTime? FLlegada2 { get; set; }

    public string Posicion { get; set; } = null!;

    public int UltimoIdPlazaDestino { get; set; }

    public int UltimoIdDestinatario { get; set; }

    public int UltimoIdAreaViaje { get; set; }

    public int UltimoNoViaje { get; set; }

    public int IdEstacion { get; set; }

    public int UltimoIdAreapedido { get; set; }

    public int UltimoIdPedido { get; set; }

    public int OrigenStatus { get; set; }

    public string Cargadovacio { get; set; } = null!;

    public DateTime? Posdate { get; set; }

    public decimal? Poslon { get; set; }

    public decimal? Poslat { get; set; }

    public DateTime? FechaVenceFianza { get; set; }

    public int UltimoIdPedidopk { get; set; }

    public int? IdGenestado { get; set; }

    public int LocalForaneo { get; set; }

    public int Modulo { get; set; }

    public int UltimoIdMovimiento { get; set; }

    public decimal RendCiclo { get; set; }

    public decimal RendContinuo { get; set; }

    public int? LitrosCapacidad { get; set; }

    public string Capacidad { get; set; } = null!;

    public virtual DespEstacione IdEstacionNavigation { get; set; } = null!;

    public virtual GeneralEstado? IdGenestadoNavigation { get; set; }

    public virtual MttoMarcasUnidade IdMarcaNavigation { get; set; } = null!;

    public virtual DespStatusRemolque IdStatusNavigation { get; set; } = null!;

    public virtual MttoTiposUnidade IdTipoNavigation { get; set; } = null!;

    public virtual TraficoCliente UltimoIdDestinatarioNavigation { get; set; } = null!;

    public virtual DespPedido UltimoIdPedidopkNavigation { get; set; } = null!;

    public virtual TraficoPlaza UltimoIdPlazaDestinoNavigation { get; set; } = null!;
}
