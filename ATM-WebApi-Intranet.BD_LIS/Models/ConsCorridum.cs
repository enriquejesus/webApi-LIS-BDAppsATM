using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsCorridum
{
    public int IdCorrida { get; set; }

    public DateTime FechaInicio { get; set; }

    public int IdStatuscorrida { get; set; }

    public int IdRecorrido { get; set; }

    public string IdRemolque { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdIngresar { get; set; } = null!;

    public string IdUnidad { get; set; } = null!;

    public int IdOperador { get; set; }

    public virtual ICollection<ConsEmbarqueforaneo> ConsEmbarqueforaneos { get; set; } = new List<ConsEmbarqueforaneo>();

    public virtual SeguridadUsuario IdIngresarNavigation { get; set; } = null!;

    public virtual PersonalPersonal IdOperadorNavigation { get; set; } = null!;

    public virtual ConsRecorrido IdRecorridoNavigation { get; set; } = null!;

    public virtual MttoUnidade IdRemolqueNavigation { get; set; } = null!;

    public virtual ConsStatuscorridum IdStatuscorridaNavigation { get; set; } = null!;

    public virtual MttoUnidade IdUnidadNavigation { get; set; } = null!;
}
