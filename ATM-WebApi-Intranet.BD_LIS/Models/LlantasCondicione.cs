using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LlantasCondicione
{
    public int IdCondicion { get; set; }

    public string Codigotmc { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string Desecho { get; set; } = null!;

    public string Pagina { get; set; } = null!;

    public int Categoria { get; set; }

    public int Areaenllanta { get; set; }

    public virtual ICollection<Llanta> Llanta { get; set; } = new List<Llanta>();

    public virtual ICollection<LlantasMvto> LlantasMvtos { get; set; } = new List<LlantasMvto>();

    public virtual ICollection<LlantasRevisionDetalle> LlantasRevisionDetalles { get; set; } = new List<LlantasRevisionDetalle>();
}
