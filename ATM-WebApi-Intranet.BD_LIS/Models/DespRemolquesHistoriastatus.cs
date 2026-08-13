using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespRemolquesHistoriastatus
{
    public int IdConsecutivo { get; set; }

    public int IdStatus { get; set; }

    public DateTime? FEstatus { get; set; }

    public int UltimoIdDestinatario { get; set; }

    public int UltimoIdPlazaDestino { get; set; }

    public string IdUsuario { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public int IdControl { get; set; }

    public int UltimoIdAreaViaje { get; set; }

    public int UltimoNoViaje { get; set; }

    public int OrigenStatus { get; set; }

    public int IdMovimientoTlocal { get; set; }

    public int IdRegistroEntsal { get; set; }

    public string Posicion { get; set; } = null!;

    public string Observaciones { get; set; } = null!;

    public int Modulo { get; set; }

    public virtual ICollection<DespRemolquesHistoriastatuspedido> DespRemolquesHistoriastatuspedidos { get; set; } = new List<DespRemolquesHistoriastatuspedido>();

    public virtual DespRemolquecontrol IdControlNavigation { get; set; } = null!;

    public virtual TlocalMovimiento IdMovimientoTlocalNavigation { get; set; } = null!;

    public virtual DespRegistroEntsal IdRegistroEntsalNavigation { get; set; } = null!;

    public virtual DespStatusRemolque IdStatusNavigation { get; set; } = null!;

    public virtual TraficoViaje TraficoViaje { get; set; } = null!;

    public virtual TraficoCliente UltimoIdDestinatarioNavigation { get; set; } = null!;

    public virtual TraficoPlaza UltimoIdPlazaDestinoNavigation { get; set; } = null!;
}
