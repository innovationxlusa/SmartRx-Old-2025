using PMS.Core.Models.Prescription;
using System;
using System.Collections.Generic;
using System.Text;

namespace PMS.Core.Data.Prescription.Interfaces
{
  public  interface IRegisteredUserPrescriptionInfoRepository
    {
        IEnumerable<UserWiseFolder> GetUserFolderList(string userId);
        int AddUserFolder(UserWiseFolder model);
        int EditUserFolder(UserWiseFolder model);
        Int64 GetNewUniqueFileID();
        int CreateFileSequence(Int64 uniqueFileId, string filePath);
        int Create(PrescriptionInfo prescription);
        int CreateUserWiseFile(PrescriptionInfo prescription);
        IEnumerable<UserWiseFile> GetUserFileList(UserWiseFolder model, string filePath);
        int DeleteFile(string fileId);
        int DeleteFolder(Int64 folderId);
        int MoveFileAcrossFolder(PrescriptionInfo model);
        IEnumerable<UserWiseAllFile> GetUserAllFileList(UserWiseFolder model, string filePath);
        PrescriptionInfo LoadTag(string fileId);
        int InsertTag(PrescriptionInfo model);
        SmartRXMaster GetSmartRXMaster(string prescriptionId);
        IEnumerable<SmartRXMedicineDetails> GetSmartRXMedicineDetails(string prescriptionId);
        IEnumerable<SmartRXInvestigationDetails> GetSmartRXInvestigationDetails(string prescriptionId);
        IEnumerable<UserWiseFile> GetUserFileListForSmartView(UserWiseFolder model, string filePath);
        IEnumerable<UserWiseFolder> GetUserFolderListForSmartView(string userId);
        int UpdateSmartRxRequest(string prescriptionId);
    }
}
