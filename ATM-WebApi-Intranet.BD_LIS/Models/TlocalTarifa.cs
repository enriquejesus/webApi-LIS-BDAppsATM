using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalTarifa
{
    public int IdTarifa { get; set; }

    public int IdTipoMovimiento { get; set; }

    public int IdTipoMoneda { get; set; }

    public int IdArea { get; set; }

    public int TodoTipoMovimiento { get; set; }

    public int IdCliente { get; set; }

    public decimal Tarifa { get; set; }

    public int TodoCliente { get; set; }

    public int IdMonedaMov { get; set; }

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual TraficoCliente IdClienteNavigation { get; set; } = null!;

    public virtual ComprasTipoMonedum IdMonedaMovNavigation { get; set; } = null!;

    public virtual ComprasTipoMonedum IdTipoMonedaNavigation { get; set; } = null!;

    public virtual TlocalTipomov IdTipoMovimientoNavigation { get; set; } = null!;
}
