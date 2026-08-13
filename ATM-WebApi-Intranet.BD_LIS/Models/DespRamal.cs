using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespRamal
{
    public int IdRamal { get; set; }

    public int IdRuta { get; set; }

    public int Secuencia { get; set; }

    public int Kms { get; set; }

    public int KmsReparto { get; set; }

    public string Ramal { get; set; } = null!;

    public int IdPlaza { get; set; }

    public string Tiempo { get; set; } = null!;

    public string TiempoReparto { get; set; } = null!;

    public int Minutos { get; set; }

    public int MinutosReparto { get; set; }

    public int Base { get; set; }

    public int KmsDescuentoOperador { get; set; }

    public string ListaClientesdescto { get; set; } = null!;

    public virtual ICollection<DespRamalCasetum> DespRamalCaseta { get; set; } = new List<DespRamalCasetum>();

    public virtual TraficoRutum IdRutaNavigation { get; set; } = null!;
}
