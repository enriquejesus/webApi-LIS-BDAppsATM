using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Idioma
{
    public int IdIdioma { get; set; }

    public string Nombre { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public virtual ICollection<Ayudum> Ayuda { get; set; } = new List<Ayudum>();

    public virtual ICollection<ConsultaAlineacionIdioma> ConsultaAlineacionIdiomas { get; set; } = new List<ConsultaAlineacionIdioma>();

    public virtual ICollection<ConsultaDetalleIdioma> ConsultaDetalleIdiomas { get; set; } = new List<ConsultaDetalleIdioma>();

    public virtual ICollection<EstatusCatalogoIdioma> EstatusCatalogoIdiomas { get; set; } = new List<EstatusCatalogoIdioma>();

    public virtual EstatusCatalogo EstatusNavigation { get; set; } = null!;

    public virtual ICollection<EtiquetaIdioma> EtiquetaIdiomas { get; set; } = new List<EtiquetaIdioma>();

    public virtual ICollection<MensajeClasificacionIdioma> MensajeClasificacionIdiomas { get; set; } = new List<MensajeClasificacionIdioma>();

    public virtual ICollection<MensajeIdioma> MensajeIdiomas { get; set; } = new List<MensajeIdioma>();

    public virtual ICollection<Pai> Pais { get; set; } = new List<Pai>();

    public virtual ICollection<SugerenciaEstatusIdioma> SugerenciaEstatusIdiomas { get; set; } = new List<SugerenciaEstatusIdioma>();

    public virtual ICollection<Video> Videos { get; set; } = new List<Video>();
}
