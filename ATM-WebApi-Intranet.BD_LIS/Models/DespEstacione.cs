using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespEstacione
{
    public int IdEstacion { get; set; }

    public string Nombre { get; set; } = null!;

    public string NombreLargo { get; set; } = null!;

    public int? StatusTractorsalida { get; set; }

    public int? StatusRem1salida { get; set; }

    public int? StatusRem2salida { get; set; }

    public int? StatusTractorentrada { get; set; }

    public int? StatusRem1entrada { get; set; }

    public int? StatusRem2entrada { get; set; }

    public decimal? Poslat { get; set; }

    public decimal? Poslon { get; set; }

    public int Accionstatusrempedido { get; set; }

    public int IdStatusrempedido { get; set; }

    public int IdArea { get; set; }

    public int IdPlaza { get; set; }

    public string IpBarreraelectronica { get; set; } = null!;

    public int? IdEncargado { get; set; }

    public virtual ICollection<DespAntenatransponder> DespAntenatransponders { get; set; } = new List<DespAntenatransponder>();

    public virtual ICollection<DespRegistroEntsalTiposeg> DespRegistroEntsalTiposegs { get; set; } = new List<DespRegistroEntsalTiposeg>();

    public virtual ICollection<DespRemolque> DespRemolques { get; set; } = new List<DespRemolque>();

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual TraficoPlaza IdPlazaNavigation { get; set; } = null!;

    public virtual DespStatusRemolque IdStatusrempedidoNavigation { get; set; } = null!;

    public virtual ICollection<MttoUnidade> MttoUnidades { get; set; } = new List<MttoUnidade>();

    public virtual ICollection<PersonalPersonal> PersonalPersonals { get; set; } = new List<PersonalPersonal>();
}
