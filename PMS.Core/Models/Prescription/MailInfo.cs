using System;
using System.Collections.Generic;
using System.Text;

namespace PMS.Core.Models.Prescription
{
   public class MailInfo
    {
        public string MailTo { get; set; }
        public string MailSubject { get; set; }
        public string MailBody { get; set; }
        public string AttachedFileName { get; set; }
    }
}
