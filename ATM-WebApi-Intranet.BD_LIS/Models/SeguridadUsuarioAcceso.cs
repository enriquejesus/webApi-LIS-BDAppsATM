using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SeguridadUsuarioAcceso
{
    /// <summary>
    /// Llave identity de la tabla.
    /// </summary>
    public int IdSegUsuarioAcceso { get; set; }

    /// <summary>
    /// Id del usuario que pertenece el registro.
    /// </summary>
    public string? IdUsuario { get; set; }

    /// <summary>
    /// Área que corresponde el permiso.
    /// </summary>
    public int? IdArea { get; set; }

    /// <summary>
    /// Acceso que corresponde el acceso, el id_acceso corresponde a la tabla seguridad_Accesos.
    /// </summary>
    public int? IdAcceso { get; set; }

    /// <summary>
    /// Departamento al que pertenece el permiso.
    /// </summary>
    public int? IdDepto { get; set; }

    /// <summary>
    /// Tipo de personal al que tiene acceso el usuario.
    /// </summary>
    public string TipoEmpleado { get; set; } = null!;

    /// <summary>
    /// Tipo de unidad al que tiene acceso el usuario
    /// </summary>
    public string IdTipoUnidad { get; set; } = null!;

    /// <summary>
    /// Empresa a la que tiene acceso
    /// </summary>
    public int IdMultiEmpresa { get; set; }

    /// <summary>
    /// Patio a los que tiene acceso, relacion con tabla desp_estaciones
    /// </summary>
    public int IdPatio { get; set; }

    public int IdBanco { get; set; }

    public virtual SeguridadAcceso? IdAccesoNavigation { get; set; }

    public virtual GeneralArea? IdAreaNavigation { get; set; }

    public virtual SeguridadUsuario? IdUsuarioNavigation { get; set; }
}
