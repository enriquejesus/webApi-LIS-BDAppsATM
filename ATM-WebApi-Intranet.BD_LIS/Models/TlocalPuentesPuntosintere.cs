using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalPuentesPuntosintere
{
    public int IdConsecutivo { get; set; }

    public string Descripcion { get; set; } = null!;

    public int IdPuente { get; set; }

    public int Id { get; set; }

    public int IdClasificacion { get; set; }

    public virtual TlocalClasificacionpunto IdClasificacionNavigation { get; set; } = null!;

    public virtual DespPuntointere IdNavigation { get; set; } = null!;

    public virtual TlocalPuente IdPuenteNavigation { get; set; } = null!;
}
