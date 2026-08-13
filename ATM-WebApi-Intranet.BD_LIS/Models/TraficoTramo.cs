using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoTramo
{
    public int IdTramo { get; set; }

    public int IdPlazaOrigen { get; set; }

    public int IdPlazaDestino { get; set; }

    public int KmsTramo { get; set; }

    public decimal TiempoTramo { get; set; }

    public decimal IncentivoTramo { get; set; }

    public decimal TiempoCd { get; set; }

    public string DescTramo { get; set; } = null!;

    public string? CausaIncentivo { get; set; }

    public string? ClasificacionTramo { get; set; }

    public int? IdTipoOperacion { get; set; }

    public int? KmsAsfalto { get; set; }

    public int? KmsTerraceria { get; set; }

    public virtual ICollection<DespPedidoRenglon> DespPedidoRenglons { get; set; } = new List<DespPedidoRenglon>();

    public virtual TraficoPlaza IdPlazaDestinoNavigation { get; set; } = null!;

    public virtual TraficoPlaza IdPlazaOrigenNavigation { get; set; } = null!;

    public virtual ICollection<TraficoCargassugeridastramo> TraficoCargassugeridastramos { get; set; } = new List<TraficoCargassugeridastramo>();

    public virtual ICollection<TraficoCombustestportramo> TraficoCombustestportramos { get; set; } = new List<TraficoCombustestportramo>();

    public virtual ICollection<TraficoRenglonRutum> TraficoRenglonRuta { get; set; } = new List<TraficoRenglonRutum>();

    public virtual ICollection<TraficoRenglonViaje> TraficoRenglonViajes { get; set; } = new List<TraficoRenglonViaje>();

    public virtual ICollection<TraficoTarifasEnAutopistum> TraficoTarifasEnAutopista { get; set; } = new List<TraficoTarifasEnAutopistum>();

    public virtual ICollection<TraficoCasetum> IdCaseta { get; set; } = new List<TraficoCasetum>();
}
