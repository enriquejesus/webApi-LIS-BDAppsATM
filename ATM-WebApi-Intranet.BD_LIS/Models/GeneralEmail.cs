using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralEmail
{
    public int IdEmail { get; set; }

    public string EmailTo { get; set; } = null!;

    public string EmailFrom { get; set; } = null!;

    public string EmailCc { get; set; } = null!;

    public string EmailBcc { get; set; } = null!;

    public string EmailSubject { get; set; } = null!;

    public string EmailBody { get; set; } = null!;
}
