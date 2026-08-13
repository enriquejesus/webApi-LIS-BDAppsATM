namespace ATM_WebApi_Intranet.Models
{
    public class EmailSettings
    {
        public string SmtpServer { get; set; } = null!;
        public int SmtpPort { get; set; }
        public bool EnableSsl { get; set; }
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string FromEmail { get; set; } = null!;
        public string FromName { get; set; } = null!;
    }

    public class EmailRecipients
    {
        public List<string> IngresoUnidades { get; set; } = new List<string>();
    }

}
