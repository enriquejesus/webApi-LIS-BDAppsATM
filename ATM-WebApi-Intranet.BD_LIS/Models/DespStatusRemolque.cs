using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespStatusRemolque
{
    public int IdStatus { get; set; }

    public string Nombre { get; set; } = null!;

    public string? ClaveEstatus { get; set; }

    public string Anden { get; set; } = null!;

    public virtual ICollection<DespEstacione> DespEstaciones { get; set; } = new List<DespEstacione>();

    public virtual ICollection<DespFormatoconsultaremolquesdet> DespFormatoconsultaremolquesdets { get; set; } = new List<DespFormatoconsultaremolquesdet>();

    public virtual ICollection<DespRemolque> DespRemolques { get; set; } = new List<DespRemolque>();

    public virtual ICollection<DespRemolquesHistoriastatus> DespRemolquesHistoriastatuses { get; set; } = new List<DespRemolquesHistoriastatus>();

    public virtual ICollection<MttoUnidade> MttoUnidades { get; set; } = new List<MttoUnidade>();
}
