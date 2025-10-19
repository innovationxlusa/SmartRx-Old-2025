using PMS.Core.Models.Prescription;
using PMS.Core.Utility.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace PMS.Core.BLL.Prescription.Interfaces
{
   public interface IUnregisteredUserPrescriptionInfoManager
    {
        Int64 GetNewUniqueFileID();
        void CreateFileSequence(Int64 uniqueFileId, string filePath);
        Message Create(PrescriptionInfo prescription);
    }
}
