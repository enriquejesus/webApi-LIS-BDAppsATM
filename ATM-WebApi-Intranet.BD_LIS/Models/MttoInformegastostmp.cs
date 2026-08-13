using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoInformegastostmp
{
    public int? IdAreaunidad { get; set; }

    public string? IdUnidad { get; set; }

    public decimal CostoMoEne { get; set; }

    public decimal CostoInsumosEne { get; set; }

    public int? IdDeptounidad { get; set; }

    public decimal CostoTeEne { get; set; }

    public int? IdAreaordenmtto { get; set; }

    public decimal CostoCombEne { get; set; }

    public int? IdOrdenmtto { get; set; }

    public decimal CostoGvEne { get; set; }

    public string IdActividad { get; set; } = null!;

    public decimal CostoMoFeb { get; set; }

    public decimal TotalManoObra { get; set; }

    public decimal CostoInsumosFeb { get; set; }

    public decimal TotalInsumos { get; set; }

    public decimal CostoTeFeb { get; set; }

    public decimal TotalMoExt { get; set; }

    public decimal CostoCombFeb { get; set; }

    public decimal TotalInsumosExt { get; set; }

    public decimal CostoGvFeb { get; set; }

    public int? IdAreaalmacen { get; set; }

    public decimal CostoMoMar { get; set; }

    public int? IdAlmacen { get; set; }

    public decimal CostoInsumosMar { get; set; }

    public int? IdValealmacen { get; set; }

    public decimal CostoTeMar { get; set; }

    public string? IdInsumo { get; set; }

    public decimal CostoCombMar { get; set; }

    public string? EstadoInsumo { get; set; }

    public decimal CostoGvMar { get; set; }

    public int? Consignacion { get; set; }

    public decimal CostoMoAbr { get; set; }

    public string? NoEconomico { get; set; }

    public decimal CostoInsumosAbr { get; set; }

    public DateTime? FechaComprareq { get; set; }

    public decimal CostoTeAbr { get; set; }

    public decimal CantidadInsumo { get; set; }

    public decimal CostoCombAbr { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal CostoGvAbr { get; set; }

    public int? RenglonCi { get; set; }

    public decimal CostoMoMay { get; set; }

    public DateTime? FechaCombus { get; set; }

    public decimal CostoInsumosMay { get; set; }

    public int? KmsCombus { get; set; }

    public decimal CostoTeMay { get; set; }

    public decimal ConsumoCombus { get; set; }

    public decimal CostoCombMay { get; set; }

    public decimal PrecioCombus { get; set; }

    public decimal CostoGvMay { get; set; }

    public decimal TotalCombus { get; set; }

    public decimal CostoMoJun { get; set; }

    public decimal ConsumoAceite { get; set; }

    public decimal CostoInsumosJun { get; set; }

    public decimal PrecioAceite { get; set; }

    public decimal CostoTeJun { get; set; }

    public decimal TotalAceite { get; set; }

    public decimal CostoCombJun { get; set; }

    public int TipoDoc { get; set; }

    public decimal CostoGvJun { get; set; }

    public int IdAreacvgastos { get; set; }

    public decimal CostoMoJul { get; set; }

    public int IdFoliocvgastos { get; set; }

    public decimal CostoInsumosJul { get; set; }

    public decimal TotalCvgastos { get; set; }

    public decimal CostoTeJul { get; set; }

    public string Mes { get; set; } = null!;

    public decimal CostoCombJul { get; set; }

    public string Anno { get; set; } = null!;

    public decimal CostoGvJul { get; set; }

    public decimal CostoMoAgo { get; set; }

    public decimal CostoInsumosAgo { get; set; }

    public decimal CostoTeAgo { get; set; }

    public decimal CostoCombAgo { get; set; }

    public decimal CostoGvAgo { get; set; }

    public decimal CostoMoSept { get; set; }

    public decimal CostoInsumosSept { get; set; }

    public decimal CostoTeSept { get; set; }

    public decimal CostoCombSept { get; set; }

    public decimal CostoGvSept { get; set; }

    public decimal CostoMoOct { get; set; }

    public decimal CostoInsumosOct { get; set; }

    public decimal CostoTeOct { get; set; }

    public decimal CostoCombOct { get; set; }

    public decimal CostoGvOct { get; set; }

    public decimal CostoMoNov { get; set; }

    public decimal CostoInsumosNov { get; set; }

    public decimal CostoTeNov { get; set; }

    public decimal CostoCombNov { get; set; }

    public decimal CostoGvNov { get; set; }

    public decimal CostoMoDic { get; set; }

    public decimal CostoInsumosDic { get; set; }

    public decimal CostoTeDic { get; set; }

    public decimal CostoCombDic { get; set; }

    public decimal CostoGvDic { get; set; }

    public string HijaAsignada { get; set; } = null!;
}
