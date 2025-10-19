using PMS.Core.Models.Prescription;
using System;
using System.Collections.Generic;
using System.Text;

namespace PMS.Core.Data.Prescription.Interfaces
{
   public interface IUnregisteredUserPrescriptionInfoRepository
    {
        Int64 GetNewUniqueFileID();
        int CreateFileSequence(Int64 uniqueFileId, string filePath);
        int Create(PrescriptionInfo prescription);
    }
}
