using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoParametro
{
    public int PlazaExpedicion { get; set; }

    public int AnioTrabajo { get; set; }

    public int? ConceptoSueldo { get; set; }

    public int IdArea { get; set; }

    public int? DirectorGeneral { get; set; }

    public int Cobranza { get; set; }

    public int? RecursosHumanos { get; set; }

    public int ConsecutivoGuia { get; set; }

    public int ConsecutivoLiquidacion { get; set; }

    public int ConsecutivoViaje { get; set; }

    public int ConsecutivoCarga { get; set; }

    public int ConsecutivoAnticipo { get; set; }

    public int? ConsecutivoNotacredito { get; set; }

    public int? ConsecutivoDeposito { get; set; }

    public int? ConsecutivoMovimiento { get; set; }

    public int? ConsecutivoNotacargo { get; set; }

    public int? NoTransferenciaCobranza { get; set; }

    public int? ConsecutivoPoliza { get; set; }

    public int? IdArealmacencomb { get; set; }

    public int? IdDeptocomb { get; set; }

    public DateTime? FechaCierre { get; set; }

    public decimal IncentivoRend { get; set; }

    public int? CantDias { get; set; }

    public decimal Iva { get; set; }

    public string PeriodoNomina { get; set; } = null!;

    public string? DiaSemana { get; set; }

    public string? CtaIngresos { get; set; }

    public string? CtaIva { get; set; }

    public string? SubctaIva { get; set; }

    public string? CtaIvaEgresos { get; set; }

    public string? SubctaIvaEgresos { get; set; }

    public int? ConsecutivoSalario { get; set; }

    public string? ConsecutivoComp { get; set; }

    public int? IdDeptoTrafico { get; set; }

    public decimal? MaximoAjusteDep { get; set; }

    public string ConsecAnticipoAuto { get; set; } = null!;

    public int IdAreapago { get; set; }

    public string LeyendaTipoServicio { get; set; } = null!;

    public string LeyendaRegimenFiscal { get; set; } = null!;

    public int ConsecutivoValecomb { get; set; }

    public int ConsecutivoPedido { get; set; }

    public int ConsecutivoNumpedido { get; set; }

    public int? ConsecutivoLiquidacionPreliq { get; set; }

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual TraficoPlaza PlazaExpedicionNavigation { get; set; } = null!;
}
