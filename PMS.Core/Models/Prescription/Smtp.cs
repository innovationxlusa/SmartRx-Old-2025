using System;
using System.Collections.Generic;
using System.Text;

namespace PMS.Core.Models.Prescription
{
   public class Smtp
    {
        public string CompanyID { get; set; }
        public string Server { get; set; }
        public int Port { get; set; }
        public bool UseDefaultCredentials { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool EnableSsl { get; set; }
        public int Timeout { get; set; }
        public string SenderMail { get; set; }
        public string SenderName { get; set; }
    }
}
