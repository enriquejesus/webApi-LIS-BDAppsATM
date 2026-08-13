using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoCargassugerida
{
    public int IdCargasugerida { get; set; }

    public int IdArea { get; set; }

    public int NoViaje { get; set; }

    public int StatusSugerencia { get; set; }

    public decimal Rendimiento { get; set; }

    public int IdRuta { get; set; }

    public int Tanquelleno { get; set; }

    public int Litrosactuales { get; set; }

    public int Litrosterminar { get; set; }

    public int Cargascalculadas { get; set; }

    public int Valesgenerados { get; set; }

    public virtual TraficoRutum IdRutaNavigation { get; set; } = null!;

    public virtual ICollection<TraficoCargassugeridasdet> TraficoCargassugeridasdets { get; set; } = new List<TraficoCargassugeridasdet>();

    public virtual ICollection<TraficoCargassugeridastramo> TraficoCargassugeridastramos { get; set; } = new List<TraficoCargassugeridastramo>();

    public virtual TraficoViaje TraficoViaje { get; set; } = null!;
}
