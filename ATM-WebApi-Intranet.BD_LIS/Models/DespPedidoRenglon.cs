using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPedidoRenglon
{
    public int IdMovimiento { get; set; }

    public int Origen { get; set; }

    public int Operador { get; set; }

    public int IdRuta { get; set; }

    public int IdTipomov { get; set; }

    public int IdArea { get; set; }

    public int IdPedido { get; set; }

    public int Consecutivo { get; set; }

    public int? IdConfirmacion { get; set; }

    public string VacioCargado { get; set; } = null!;

    public DateTime? FEspInicio { get; set; }

    public DateTime? FRealInicio { get; set; }

    public DateTime? FEspLlegada { get; set; }

    public DateTime? FRealLlegada { get; set; }

    public string? Observaciones { get; set; }

    public int? NoViaje { get; set; }

    public int Destino { get; set; }

    public int IdCliente { get; set; }

    public int Cantidad { get; set; }

    public string? EntregarEn { get; set; }

    public int IdTramo { get; set; }

    public virtual TraficoPlaza DestinoNavigation { get; set; } = null!;

    public virtual TraficoCliente IdClienteNavigation { get; set; } = null!;

    public virtual TraficoRutum IdRutaNavigation { get; set; } = null!;

    public virtual DespTipomovimiento IdTipomovNavigation { get; set; } = null!;

    public virtual TraficoTramo IdTramoNavigation { get; set; } = null!;

    public virtual PersonalPersonal OperadorNavigation { get; set; } = null!;

    public virtual TraficoPlaza OrigenNavigation { get; set; } = null!;
}
