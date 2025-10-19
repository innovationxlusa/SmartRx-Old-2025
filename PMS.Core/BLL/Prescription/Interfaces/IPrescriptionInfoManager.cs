using PMS.Core.Models.Prescription;
using PMS.Core.Utility.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace PMS.Core.BLL.Prescription.Interfaces
{
   public interface IPrescriptionInfoManager
    {
        IEnumerable<PrescriptionInfo> GetAll();
        Message Create(PrescriptionInfo prescription);
    }
}
