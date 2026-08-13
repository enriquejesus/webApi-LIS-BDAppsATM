using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SeguridadAcceso
{
    /// <summary>
    /// Llave primaria de la tabla, este valor será el que siempre utilizara el acceso ingresado por primera vez.
    /// </summary>
    public int IdAcceso { get; set; }

    /// <summary>
    /// Nombre utilizado para mostrar en título de columnas, esto en grid’s dentro de catálogo de usuarios en SeguridadZAM.
    /// </summary>
    public string Nombre { get; set; } = null!;

    /// <summary>
    /// Sera descrito el acceso con claridad para el entendimiento del usuario.
    /// </summary>
    public string Descripcion { get; set; } = null!;

    /// <summary>
    /// Campo utilizado para identificar el nombre interno de las columnas dentro del grid cargado.
    /// </summary>
    public string Alias { get; set; } = null!;

    /// <summary>
    /// Orden que se utilizara para el cargado de los grids.
    /// </summary>
    public int Orden { get; set; }

    /// <summary>
    /// Con ese se identificará que tipo de acceso para el cargado de grid’s (1- procesos. 2-almacen. 3-Tipo personal. 4-Tipo Unidades)
    /// </summary>
    public int TipoAcceso { get; set; }

    /// <summary>
    /// Estatus del registro, activo y baja.
    /// </summary>
    public bool Estatus { get; set; }

    public virtual ICollection<SeguridadUsuarioAcceso> SeguridadUsuarioAccesos { get; set; } = new List<SeguridadUsuarioAcceso>();
}
