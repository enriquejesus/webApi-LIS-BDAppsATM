using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRutaDatosxml
{
    public int IdRuta { get; set; }

    public decimal DistanciaTotal { get; set; }

    public decimal DistanciaCargado { get; set; }

    public decimal? DistanciaVacio { get; set; }

    public decimal TiempoTotal { get; set; }

    public decimal TiempoConduciendo { get; set; }

    public decimal TiempoParadas { get; set; }

    public decimal TiempoDescansando { get; set; }

    public decimal? TiempoGasolineras { get; set; }

    public int ParadasTotal { get; set; }

    public int ParadasProgramadas { get; set; }

    public int ParadasDescanso { get; set; }

    public int ParadasGasolineras { get; set; }

    public decimal? CostoTotal { get; set; }

    public decimal CostoCasetas { get; set; }

    public decimal CostoCombustible { get; set; }

    public decimal CostoChofer { get; set; }

    public decimal? CostoDescansos { get; set; }

    public decimal CostoMantenimiento { get; set; }

    public decimal CostoLlantas { get; set; }

    public decimal CostoDepreciacion { get; set; }

    public decimal CostoFijos { get; set; }

    public decimal? CostoVariables { get; set; }

    public decimal CostoKm { get; set; }

    public string? NombreVehiculo { get; set; }

    public string? TipoVehiculo { get; set; }

    public string? Configuracion { get; set; }

    public int? Ejes { get; set; }

    public decimal? RendimientoCargado { get; set; }

    public decimal? RendimientoVacio { get; set; }

    public decimal? TiempoGasolinera2 { get; set; }

    public decimal? CostoLitro { get; set; }

    public decimal? CostoKm2 { get; set; }

    public virtual TraficoRutum IdRutaNavigation { get; set; } = null!;
}
