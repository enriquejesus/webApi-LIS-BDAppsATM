using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsActividadembarque
{
    public int IdActividad { get; set; }

    public string DescActividad { get; set; } = null!;

    public virtual ICollection<ConsEmbarqueforaneodet> ConsEmbarqueforaneodetIdActividaddestinoprogNavigations { get; set; } = new List<ConsEmbarqueforaneodet>();

    public virtual ICollection<ConsEmbarqueforaneodet> ConsEmbarqueforaneodetIdActividaddestinorealNavigations { get; set; } = new List<ConsEmbarqueforaneodet>();

    public virtual ICollection<ConsEmbarqueforaneodet> ConsEmbarqueforaneodetIdActividadorigenprogNavigations { get; set; } = new List<ConsEmbarqueforaneodet>();

    public virtual ICollection<ConsEmbarqueforaneodet> ConsEmbarqueforaneodetIdActividadorigenrealNavigations { get; set; } = new List<ConsEmbarqueforaneodet>();
}
