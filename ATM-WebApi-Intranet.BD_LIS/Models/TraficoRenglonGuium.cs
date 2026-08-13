using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRenglonGuium
{
    public int IdArea { get; set; }

    public int Consecutivo { get; set; }

    public int NoGuia { get; set; }

    public int? IdProducto { get; set; }

    public int? IdFraccion { get; set; }

    public decimal Cantidad { get; set; }

    public int? Embalaje { get; set; }

    public string? DescripcionProducto { get; set; }

    public decimal Peso { get; set; }

    public decimal VolumenM3 { get; set; }

    public decimal PesoEstimado { get; set; }

    public decimal Importe { get; set; }

    public decimal ImporteReparto { get; set; }

    public decimal Volumen20 { get; set; }

    public decimal VolumenNatural { get; set; }

    public decimal VolumenCarga { get; set; }

    public decimal VolumenDescarga { get; set; }

    public decimal PrecioPemex { get; set; }

    public decimal PesoEspecifico { get; set; }

    public decimal Temperatura { get; set; }

    public decimal TemperaturaCarga { get; set; }

    public decimal TemperaturaDescarga { get; set; }

    public int IdUnidadMedida { get; set; }

    public decimal PesoBruto { get; set; }

    public decimal PesoTara { get; set; }

    public string Sku { get; set; } = null!;

    public string UnidadMedida { get; set; } = null!;

    public string Linea { get; set; } = null!;

    public string Clase { get; set; } = null!;

    public string Subclase { get; set; } = null!;

    public int NumCorrelativoCte { get; set; }

    public decimal Volumen20Descarga { get; set; }

    public int IdOrigen { get; set; }

    public int IdDestino { get; set; }

    public int? NumPiezas { get; set; }

    public string? Dimensiones { get; set; }

    public decimal PesoKgs { get; set; }

    public decimal ValorMercancia { get; set; }

    public decimal IdMonedaValorMercancia { get; set; }

    public string? UuidComercioExterior { get; set; }

    public int? IdOrigenProducto { get; set; }

    public int? IdDestinoProducto { get; set; }

    public decimal? PesoEnKgs { get; set; }

    public string? DimensionesProducto { get; set; }

    public int? IdUbicacion { get; set; }

    public bool DatosFacturacion { get; set; }

    public string? ShipmentId { get; set; }

    public int? IdTipoMateria { get; set; }

    public string? DescripcionTipoMateria { get; set; }

    public virtual TraficoPlaza IdDestinoNavigation { get; set; } = null!;

    public virtual TraficoPlaza IdOrigenNavigation { get; set; } = null!;

    public virtual TraficoRenglonGuiaUbicacione? IdUbicacionNavigation { get; set; }

    public virtual TraficoGuium TraficoGuium { get; set; } = null!;

    public virtual TraficoProducto? TraficoProducto { get; set; }
}
