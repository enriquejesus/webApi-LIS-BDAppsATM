using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class UnidadMedidum
{
    public int IdUnidadMedida { get; set; }

    public string UnidadDeMedida { get; set; } = null!;

    public string NombreCorto { get; set; } = null!;

    public int Clase { get; set; }

    public int Esbase { get; set; }

    public decimal FactorConversionabase { get; set; }

    public int IdUnidadMedidaBase { get; set; }

    public virtual ICollection<ConsFacturadet> ConsFacturadetIdUnidadMedidaBaseNavigations { get; set; } = new List<ConsFacturadet>();

    public virtual ICollection<ConsFacturadet> ConsFacturadetIdUnidadMedidaPesoNavigations { get; set; } = new List<ConsFacturadet>();

    public virtual ICollection<ConsFacturadet> ConsFacturadetIdUnidadMedidaVolumenNavigations { get; set; } = new List<ConsFacturadet>();

    public virtual ICollection<ConsProducto> ConsProductoIdUnidadMedidaPesoNavigations { get; set; } = new List<ConsProducto>();

    public virtual ICollection<ConsProducto> ConsProductoIdUnidadMedidaVolumenNavigations { get; set; } = new List<ConsProducto>();

    public virtual ICollection<ConsSolicituddet> ConsSolicituddetIdUnidadMedidaBaseNavigations { get; set; } = new List<ConsSolicituddet>();

    public virtual ICollection<ConsSolicituddet> ConsSolicituddetIdUnidadMedidaPesoNavigations { get; set; } = new List<ConsSolicituddet>();

    public virtual ICollection<ConsSolicituddet> ConsSolicituddetIdUnidadMedidaVolumenNavigations { get; set; } = new List<ConsSolicituddet>();

    public virtual ICollection<ConsTarifaadicional> ConsTarifaadicionalIdUnidadMedidaBaseNavigations { get; set; } = new List<ConsTarifaadicional>();

    public virtual ICollection<ConsTarifaadicional> ConsTarifaadicionalIdUnidadMedidaCapturadaNavigations { get; set; } = new List<ConsTarifaadicional>();

    public virtual ICollection<ConsTarifaforaneodet> ConsTarifaforaneodetIdUnidadMedidaBaseNavigations { get; set; } = new List<ConsTarifaforaneodet>();

    public virtual ICollection<ConsTarifaforaneodet> ConsTarifaforaneodetIdUnidadMedidaCapturadaNavigations { get; set; } = new List<ConsTarifaforaneodet>();

    public virtual ICollection<ConsTarifalocaldet> ConsTarifalocaldetIdUnidadMedidaBaseNavigations { get; set; } = new List<ConsTarifalocaldet>();

    public virtual ICollection<ConsTarifalocaldet> ConsTarifalocaldetIdUnidadMedidaCapturadaNavigations { get; set; } = new List<ConsTarifalocaldet>();

    public virtual ICollection<ConsTarifamaniobrasdet> ConsTarifamaniobrasdets { get; set; } = new List<ConsTarifamaniobrasdet>();

    public virtual ICollection<Pai> PaiIdUnidadDistanciaNavigations { get; set; } = new List<Pai>();

    public virtual ICollection<Pai> PaiIdUnidadPesoNavigations { get; set; } = new List<Pai>();

    public virtual ICollection<Pai> PaiIdUnidadVolumenNavigations { get; set; } = new List<Pai>();
}
