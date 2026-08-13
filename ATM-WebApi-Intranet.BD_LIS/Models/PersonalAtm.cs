using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PersonalAtm
{
    public byte[]? FotoPersonal { get; set; }

    public string Descripcion { get; set; } = null!;

    public int IdArea { get; set; }

    public DateTime? FechaNacimiento { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public DateTime? FechaVenclicencia { get; set; }

    public DateTime? FechaVenctarjetaimss { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Direccion { get; set; }

    public string? Cp { get; set; }

    public string? Telefono { get; set; }

    public string? NivelEscolar { get; set; }

    public string? Rfc { get; set; }

    public string? Imss { get; set; }

    public string? Curp { get; set; }

    public string? FolioLicencia { get; set; }

    public string? TipoLicencia { get; set; }

    public string? Poliza { get; set; }

    public string? Sexo { get; set; }

    public string? Poblacion { get; set; }

    public string TipoEmpleado { get; set; } = null!;

    public string? Estado { get; set; }

    public string? Email { get; set; }

    public string? Calle { get; set; }

    public int? NoExterior { get; set; }

    public string? Colonia { get; set; }

    public string? Localidad { get; set; }

    public string? Referencia { get; set; }

    public string? Municipio { get; set; }

    public string? EstadoDir { get; set; }
}
