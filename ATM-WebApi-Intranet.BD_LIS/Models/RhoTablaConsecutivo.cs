using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoTablaConsecutivo
{
    public int ConsecutivoEmbargo { get; set; }

    public int ConsecutivoExtraordinario { get; set; }

    public int ConsecutivoPrestamo { get; set; }

    public int ConsecutivoAdeudo { get; set; }

    public int ConsecutivoPago { get; set; }

    public int ConsecutivoPercepcion { get; set; }

    public int ConsecutivoIncapacidad { get; set; }
}
