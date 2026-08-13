using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalDistancia
{
    public int IdConsecutivo { get; set; }

    public int IdArea { get; set; }

    public int IdCliente { get; set; }

    public int IdTipoMovimiento { get; set; }

    public int IdPuente { get; set; }

    public int TodoTipoMovimiento { get; set; }

    public int TodoCliente { get; set; }

    public int TodoPuente { get; set; }

    public int Distancia { get; set; }

    public int LocalidadOrigen { get; set; }

    public int LocalidadDestino { get; set; }

    public int Kilometros { get; set; }

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual TraficoCliente IdClienteNavigation { get; set; } = null!;

    public virtual TlocalPuente IdPuenteNavigation { get; set; } = null!;

    public virtual TlocalTipomov IdTipoMovimientoNavigation { get; set; } = null!;

    public virtual TlocalLocalidad LocalidadDestinoNavigation { get; set; } = null!;

    public virtual TlocalLocalidad LocalidadOrigenNavigation { get; set; } = null!;
}
