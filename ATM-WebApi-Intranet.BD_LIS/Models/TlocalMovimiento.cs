using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalMovimiento
{
    public int IdMovimiento { get; set; }

    public int IdTipoMovimiento { get; set; }

    public int IdPuente { get; set; }

    public int IdTipoSueldo { get; set; }

    public int IdArea { get; set; }

    public string NumMovimiento { get; set; } = null!;

    public int IdStatus { get; set; }

    public DateTime? FIniMov { get; set; }

    public DateTime? FFinMov { get; set; }

    public string StatusMov { get; set; } = null!;

    public int IdCliente { get; set; }

    public int IdOperador { get; set; }

    public string IdUnidad { get; set; } = null!;

    public string Observaciones { get; set; } = null!;

    public decimal PercepcionXMov { get; set; }

    public decimal ConceptosFavor { get; set; }

    public decimal ConceptosContra { get; set; }

    public decimal Total { get; set; }

    public int IdNomina { get; set; }

    public int IdPersonalNomina { get; set; }

    public DateTime FStatusUltimo { get; set; }

    public string? IdModifico { get; set; }

    public DateTime? FechaUltmodif { get; set; }

    public int CasoEspecial { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public decimal SueldoXDia { get; set; }

    public int? IdSolicitud { get; set; }

    public virtual ICollection<DespRemolquesHistoriastatus> DespRemolquesHistoriastatuses { get; set; } = new List<DespRemolquesHistoriastatus>();

    public virtual SeguridadUsuario? IdIngresoNavigation { get; set; }

    public virtual SeguridadUsuario? IdModificoNavigation { get; set; }

    public virtual PersonalPersonal IdOperadorNavigation { get; set; } = null!;

    public virtual TlocalPuente IdPuenteNavigation { get; set; } = null!;

    public virtual TlocalStatusmov IdStatusNavigation { get; set; } = null!;

    public virtual TlocalTipomov IdTipoMovimientoNavigation { get; set; } = null!;

    public virtual TlocalSueldo IdTipoSueldoNavigation { get; set; } = null!;

    public virtual MttoUnidade IdUnidadNavigation { get; set; } = null!;

    public virtual ICollection<TlocalAsignacionmov> TlocalAsignacionmovs { get; set; } = new List<TlocalAsignacionmov>();

    public virtual ICollection<TlocalBitacoramov> TlocalBitacoramovs { get; set; } = new List<TlocalBitacoramov>();

    public virtual ICollection<TlocalMensajeMovimiento> TlocalMensajeMovimientos { get; set; } = new List<TlocalMensajeMovimiento>();

    public virtual ICollection<TlocalMovCargoCte> TlocalMovCargoCtes { get; set; } = new List<TlocalMovCargoCte>();

    public virtual ICollection<TlocalMovCargoOp> TlocalMovCargoOps { get; set; } = new List<TlocalMovCargoOp>();

    public virtual TlocalNominaMov TlocalNominaMov { get; set; } = null!;

    public virtual ICollection<TlocalObsmovimiento> TlocalObsmovimientos { get; set; } = new List<TlocalObsmovimiento>();
}
