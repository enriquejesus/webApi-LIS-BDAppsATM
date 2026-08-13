using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class HibernateUniqueKey
{
    public string TableName { get; set; } = null!;

    public long NextHi { get; set; }
}
