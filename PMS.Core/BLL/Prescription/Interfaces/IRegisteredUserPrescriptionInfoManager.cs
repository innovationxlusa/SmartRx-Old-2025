using PMS.Core.Models.Prescription;
using PMS.Core.Utility.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace PMS.Core.BLL.Prescription.Interfaces
{
   public interface IRegisteredUserPrescriptionInfoManager
    {
        IEnumerable<UserWiseFolder> GetUserFolderList(string userId); 
        IEnumerable<UserWiseFolder> GetUserFolderListForSmartView(string userId);
        Int64 GetNewUniqueFileID();
        void CreateFileSequence(Int64 uniqueFileId, string filePath);
        Message AddUserFolder(UserWiseFolder model);
        Message EditUserFolder(UserWiseFolder model);
        Message Create(PrescriptionInfo prescription);
        IEnumerable<UserWiseFile> GetUserFileList(UserWiseFolder model, string filePath);
        Message DeleteFile(string fileName);
        Message DeleteFolder(Int64 folderId);
        Message MoveFileAcrossFolder(PrescriptionInfo model);
        IEnumerable<UserWiseAllFile> GetUserAllFileList(UserWiseFolder model,string filePath);
        IEnumerable<UserWiseFile> GetUserFileListForSmartView(UserWiseFolder model, string filePath);
        PrescriptionInfo LoadTag(string fileName);
        Message InsertTag(PrescriptionInfo model);
        SmartRXMaster GetSmartRXMaster(string prescriptionId);
        IEnumerable<SmartRXMedicineDetails> GetSmartRXMedicineDetails(string prescriptionId);
        IEnumerable<SmartRXInvestigationDetails> GetSmartRXInvestigationDetails(string prescriptionId);
        Message UpdateSmartRxRequest(string prescriptionId);
    }
}
