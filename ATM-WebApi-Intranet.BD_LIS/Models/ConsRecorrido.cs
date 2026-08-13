using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsRecorrido
{
    public int IdRecorrido { get; set; }

    public string? NumRecorrido { get; set; }

    public string Nombre { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int IdSucursalorigen { get; set; }

    public int IdSucursaldestino { get; set; }

    public int Validarec { get; set; }

    public string ListadoRutas { get; set; } = null!;

    public bool EsComplementoCp { get; set; }

    public int ChkMaestro { get; set; }

    public virtual ICollection<ConsCorridum> ConsCorrida { get; set; } = new List<ConsCorridum>();

    public virtual ICollection<ConsEmbarqueforaneo> ConsEmbarqueforaneos { get; set; } = new List<ConsEmbarqueforaneo>();

    public virtual ICollection<ConsRecorridodet> ConsRecorridodets { get; set; } = new List<ConsRecorridodet>();

    public virtual ICollection<ConsSolicitudtrayecto> ConsSolicitudtrayectos { get; set; } = new List<ConsSolicitudtrayecto>();

    public virtual ICollection<ConsTrayectodet> ConsTrayectodets { get; set; } = new List<ConsTrayectodet>();

    public virtual GeneralArea IdSucursaldestinoNavigation { get; set; } = null!;

    public virtual GeneralArea IdSucursalorigenNavigation { get; set; } = null!;
}
