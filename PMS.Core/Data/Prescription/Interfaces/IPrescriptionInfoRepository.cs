using PMS.Core.Models.Prescription;
using System;
using System.Collections.Generic;
using System.Text;

namespace PMS.Core.Data.Prescription.Interfaces
{
   public interface IPrescriptionInfoRepository
    {
        IEnumerable<PrescriptionInfo> GetAll();
        IEnumerable<PrescriptionInfo> GetAll(string MobileNo);
        Int64 GetNewUniqueFileID();
        int Create(PrescriptionInfo prescription);
    }
}
