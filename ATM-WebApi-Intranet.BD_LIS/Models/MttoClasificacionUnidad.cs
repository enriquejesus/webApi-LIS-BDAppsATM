using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoClasificacionUnidad
{
    /// <summary>
    /// Llave identity de la tabla.
    /// </summary>
    public string IdClasificacion { get; set; } = null!;

    /// <summary>
    /// Nombre que aparecerá en título de columna dentro de grid´s, esto en catálogo de usuarios con funcionalidad multi-empresa.
    /// </summary>
    public string Nombre { get; set; } = null!;

    /// <summary>
    /// Descripción detallada del tipo de unidad, entendible para usuarios.
    /// </summary>
    public string Descripcion { get; set; } = null!;

    /// <summary>
    /// Nombre que se utilizara para nombrar columna dentro del grid con funcionalidad multi-empresa.
    /// </summary>
    public string Alias { get; set; } = null!;

    /// <summary>
    /// Estatus del registro, activo y baja.
    /// </summary>
    public bool Estatus { get; set; }
}
