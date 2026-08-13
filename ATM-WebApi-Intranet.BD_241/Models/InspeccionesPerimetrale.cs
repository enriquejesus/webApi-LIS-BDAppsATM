using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_241.Models;

public partial class InspeccionesPerimetrale
{
    public int IdInspeccion { get; set; }

    public int NumeroResponsable { get; set; }

    public byte[] FotoFrontal { get; set; } = null!;

    public byte[] FotoLateralDerecha { get; set; } = null!;

    public byte[] FotoLateralIzquierda { get; set; } = null!;

    public byte[] FotoTrasera { get; set; } = null!;

    public string ComentarioGeneral { get; set; } = null!;

    public DateTime FechaRegistro { get; set; }

    public string Unidad { get; set; } = null!;

    public bool Finalizado { get; set; }

    public virtual ICollection<InspeccionDetallesFalla> InspeccionDetallesFallas { get; set; } = new List<InspeccionDetallesFalla>();

    public virtual ICollection<RegistrosMtto> RegistrosMttos { get; set; } = new List<RegistrosMtto>();
}
