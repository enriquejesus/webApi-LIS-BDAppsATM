using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespSeguimientoAsignacion
{
    public int IdSegasign { get; set; }

    public int TodoCliente { get; set; }

    public int TodaRuta { get; set; }

    public int IdArea { get; set; }

    public int IdCliente { get; set; }

    public int IdRuta { get; set; }

    public int IdSeguimiento { get; set; }

    public int TodoTipoOperacion { get; set; }

    public int TodoTipoServicio { get; set; }

    public string TipoServ { get; set; } = null!;

    public int IdTipoOperacion { get; set; }

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual TraficoCliente IdClienteNavigation { get; set; } = null!;

    public virtual TraficoRutum IdRutaNavigation { get; set; } = null!;

    public virtual DespSeguimiento IdSeguimientoNavigation { get; set; } = null!;

    public virtual DespTipooperacion IdTipoOperacionNavigation { get; set; } = null!;
}
