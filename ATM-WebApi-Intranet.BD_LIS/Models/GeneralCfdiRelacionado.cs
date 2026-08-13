using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralCfdiRelacionado
{
    public int IdCfdiRelacionado { get; set; }

    public int IdArea { get; set; }

    public int? NoGuia { get; set; }

    public int? NoLiquidacion { get; set; }

    public int? IdNcredito { get; set; }

    public int? IdNcargo { get; set; }

    public int? IdComp { get; set; }

    public int? IdMovimiento { get; set; }

    public int? IdLiqdir { get; set; }

    public int IdTipoRelacion { get; set; }

    public string Uuid { get; set; } = null!;

    public int? IdAreaRel { get; set; }

    public int? NoGuiaRel { get; set; }

    public int? NoLiquidacionRel { get; set; }

    public int? IdNcreditoRel { get; set; }

    public int? IdNcargoRel { get; set; }

    public int? IdCompRel { get; set; }

    public int? IdMovimientoRel { get; set; }

    public int? IdLiqdirRel { get; set; }

    public int? IdNotacreditog { get; set; }

    public int? TipoDoc { get; set; }

    public virtual TraficoComp? IdCompNavigation { get; set; }

    public virtual TraficoLiquidacionDirectum? IdLiqdirNavigation { get; set; }

    public virtual TraficoMovimiento? IdMovimientoNavigation { get; set; }

    public virtual TraficoNotaCargo? IdNcargoNavigation { get; set; }

    public virtual TraficoNotaCredito? IdNcreditoNavigation { get; set; }

    public virtual SatTipoRelacionCfdi IdTipoRelacionNavigation { get; set; } = null!;

    public virtual TraficoGuium? TraficoGuium { get; set; }

    public virtual TraficoLiquidacion? TraficoLiquidacion { get; set; }
}
