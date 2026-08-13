using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsRecorridodet
{
    public int IdRecorridoruta { get; set; }

    public int Orden { get; set; }

    public string Tiempoespera { get; set; } = null!;

    public string Ciclo { get; set; } = null!;

    public int IdRecorrido { get; set; }

    public int IdSucursalorigen { get; set; }

    public int IdSucursaldestino { get; set; }

    public string Tiemporuta { get; set; } = null!;

    public virtual ConsRecorrido IdRecorridoNavigation { get; set; } = null!;

    public virtual GeneralArea IdSucursaldestinoNavigation { get; set; } = null!;

    public virtual GeneralArea IdSucursalorigenNavigation { get; set; } = null!;
}
