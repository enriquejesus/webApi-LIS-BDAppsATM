using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralEstatus
{
    public int IdEstatus { get; set; }

    public string Descripcion { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public virtual ICollection<RhoConcepto> RhoConceptos { get; set; } = new List<RhoConcepto>();

    public virtual ICollection<RhoCursoinstitucion> RhoCursoinstitucions { get; set; } = new List<RhoCursoinstitucion>();

    public virtual ICollection<RhoCurso> RhoCursos { get; set; } = new List<RhoCurso>();

    public virtual ICollection<RhoCursotipo> RhoCursotipos { get; set; } = new List<RhoCursotipo>();

    public virtual ICollection<RhoEvento> RhoEventos { get; set; } = new List<RhoEvento>();

    public virtual ICollection<RhoExamenmedico> RhoExamenmedicos { get; set; } = new List<RhoExamenmedico>();

    public virtual ICollection<RhoPlancarreraNivele> RhoPlancarreraNiveles { get; set; } = new List<RhoPlancarreraNivele>();

    public virtual ICollection<RhoPlancarreraPersonal> RhoPlancarreraPersonals { get; set; } = new List<RhoPlancarreraPersonal>();

    public virtual ICollection<RhoPlancarrera> RhoPlancarreras { get; set; } = new List<RhoPlancarrera>();

    public virtual ICollection<RhoTipoexamenmedico> RhoTipoexamenmedicos { get; set; } = new List<RhoTipoexamenmedico>();
}
