using PMS.Core.Data.Prescription.Interfaces;
using PMS.Core.Models.Prescription;
using PMS.Core.Utility.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Linq;

namespace PMS.Core.Data.Prescription.Repositories
{
   public class RegisteredUserPrescriptionInfoRepository : DataCommon, IRegisteredUserPrescriptionInfoRepository
    {
        public RegisteredUserPrescriptionInfoRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<UserWiseFolder> GetUserFolderList(string userId)
        {
            _query = "SELECT * FROM  Prescription.UserWiseFolder Where UserID=@UserID";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = userId });
            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select UserWiseFolder.ConvertToModel(row);
            return null;
        }

        public IEnumerable<UserWiseFolder> GetUserFolderListForSmartView(string userId)
        {
            _query = "SELECT * FROM  Prescription.SmartView_UserWiseFolder Where UserID=@UserID";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = userId });
            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select UserWiseFolder.ConvertToModel(row);
            return null;
        }

        public IEnumerable<UserWiseFile> GetUserFileListForSmartView(UserWiseFolder model, string filePath)
        {
            _query = "Select c.Caption,c.UploadedFileName,c.UniqueFileName,a.UniqueFileID,CONVERT(varchar(12), c.SetDate,103) 'FileUploadDate', case when s.PrescriptionID IS NULL Then 0 Else 1 End IsSmartRxExists from [Prescription].[SmartView_UserWiseFile] a left join [Prescription].[SmartView_UserWiseFolder] b on a.UserID=b.UserID And a.FolderID=b.FolderID"
                        + " inner join Prescription.RegisteredPrescriptionInfo c on c.UserID = a.UserID and c.UniqueFileID = a.UniqueFileID"
                        + " left Join Prescription.SmartRXMaster s on s.PrescriptionID=c.UniqueFileID "
                        + " Where a.UserID=@UserID And a.FolderID=@FolderID";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = model.UserID });
            _inputParameters.Add(new Parameter { Name = "@FolderID", Type = DbType.String, Value = model.FolderID });
            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select UserWiseFile.ConvertToModel(row, filePath);
            return null;
        }

        public int AddUserFolder(UserWiseFolder model)
        {
            var query = new StringBuilder();
            query.Append("INSERT INTO Prescription.UserWiseFolder(FolderName, Description, UserID, SetDate)");
            query.Append(" VALUES(@FolderName, @Description, @UserID, GETDATE())");
            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@FolderName", Type = DbType.String, Value = string.IsNullOrEmpty(model.FolderName) ? (object)DBNull.Value : model.FolderName });
            _inputParameters.Add(new Parameter { Name = "@Description", Type = DbType.String, Value = string.IsNullOrEmpty(model.Description) ? (object)DBNull.Value : model.Description });
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = string.IsNullOrEmpty(model.UserID) ? (object)DBNull.Value : model.UserID });
            
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int EditUserFolder(UserWiseFolder model)
        {
            var query = new StringBuilder();
            query.Append("Update Prescription.UserWiseFolder Set FolderName=@FolderName, Description=@Description Where FolderID=@FolderID");
            
            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@FolderID", Type = DbType.String, Value = string.IsNullOrEmpty(model.FolderID) ? (object)DBNull.Value : model.FolderID });
            _inputParameters.Add(new Parameter { Name = "@FolderName", Type = DbType.String, Value = string.IsNullOrEmpty(model.FolderName) ? (object)DBNull.Value : model.FolderName });
            _inputParameters.Add(new Parameter { Name = "@Description", Type = DbType.String, Value = string.IsNullOrEmpty(model.Description) ? (object)DBNull.Value : model.Description });
            

            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public Int64 GetNewUniqueFileID()
        {
            _query = "SELECT IsNULL(Max(UniqueFileID),0) +1 UniqueFileID FROM  Prescription.UploadedFileSequence ";

            var value = _dbContext.GetSingleString(_query);
            if (!string.IsNullOrEmpty(value))
                return Convert.ToInt64(value);
            return 0;
        }

        public int CreateFileSequence(Int64 uniqueFileId, string filePath)
        {
            var query = new StringBuilder();
            query.Append("Insert into Prescription.UploadedFileSequence(UniqueFileID,FilePath) Values(@UniqueFileId,@FilePath)");

            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@UniqueFileId", Type = DbType.Int64, Value = uniqueFileId });
            _inputParameters.Add(new Parameter { Name = "@FilePath", Type = DbType.String, Value = string.IsNullOrEmpty(filePath) ? (object)DBNull.Value : filePath });

            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int Create(PrescriptionInfo prescription)
        {
            var query = new StringBuilder();
            query.Append("INSERT INTO Prescription.RegisteredPrescriptionInfo(UserID, Caption, UploadedFileName, UniqueFileID,UniqueFileName,FilePath,Tag1,Tag2,Tag3,Tag4,Tag5,SetDate)");
            query.Append(" VALUES(@UserID, @Caption, @UploadedFileName, @UniqueFileID,@UniqueFileName,@FilePath,@Tag1,@Tag2,@Tag3,@Tag4,@Tag5,GETDATE())");
            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = string.IsNullOrEmpty(prescription.UserID) ? (object)DBNull.Value : prescription.UserID });
            _inputParameters.Add(new Parameter { Name = "@Caption", Type = DbType.String, Value = string.IsNullOrEmpty(prescription.Caption) ? (object)DBNull.Value : prescription.Caption });
            _inputParameters.Add(new Parameter { Name = "@UploadedFileName", Type = DbType.String, Value = string.IsNullOrEmpty(prescription.UploadedFileName) ? (object)DBNull.Value : prescription.UploadedFileName });
            _inputParameters.Add(new Parameter { Name = "@UniqueFileID", Type = DbType.Int64, Value = prescription.UniqueFileID });
            _inputParameters.Add(new Parameter { Name = "@FIlePath", Type = DbType.String, Value = string.IsNullOrEmpty(prescription.FIlePath) ? (object)DBNull.Value : prescription.FIlePath });
            _inputParameters.Add(new Parameter { Name = "@UniqueFileName", Type = DbType.String, Value = string.IsNullOrEmpty(prescription.UniqueFileName) ? (object)DBNull.Value : prescription.UniqueFileName });
            _inputParameters.Add(new Parameter { Name = "@Tag1", Type = DbType.String, Value = string.IsNullOrEmpty(prescription.Tag1) ? (object)DBNull.Value : prescription.Tag1 });
            _inputParameters.Add(new Parameter { Name = "@Tag2", Type = DbType.String, Value = string.IsNullOrEmpty(prescription.Tag2) ? (object)DBNull.Value : prescription.Tag2 });
            _inputParameters.Add(new Parameter { Name = "@Tag3", Type = DbType.String, Value = string.IsNullOrEmpty(prescription.Tag3) ? (object)DBNull.Value : prescription.Tag3 });
            _inputParameters.Add(new Parameter { Name = "@Tag4", Type = DbType.String, Value = string.IsNullOrEmpty(prescription.Tag4) ? (object)DBNull.Value : prescription.Tag4 });
            _inputParameters.Add(new Parameter { Name = "@Tag5", Type = DbType.String, Value = string.IsNullOrEmpty(prescription.Tag5) ? (object)DBNull.Value : prescription.Tag5 });

            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int CreateUserWiseFile(PrescriptionInfo prescription)
        {
            var query = new StringBuilder();
            query.Append("INSERT INTO Prescription.UserWiseFile(UserID, FolderID, UniqueFileID, SetDate)");
            query.Append(" VALUES(@UserID, @FolderID, @UniqueFileID, GETDATE())");
            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = string.IsNullOrEmpty(prescription.UserID) ? (object)DBNull.Value : prescription.UserID });
            _inputParameters.Add(new Parameter { Name = "@FolderID", Type = DbType.String, Value = string.IsNullOrEmpty(prescription.FolderID) ? (object)DBNull.Value : prescription.FolderID });            
            _inputParameters.Add(new Parameter { Name = "@UniqueFileID", Type = DbType.Int64, Value = prescription.UniqueFileID });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public IEnumerable<UserWiseFile> GetUserFileList(UserWiseFolder model, string filePath)
        {
            _query = "Select c.Caption,c.UploadedFileName,c.UniqueFileName, a.UniqueFileID, CONVERT(varchar(12), c.SetDate,103) 'FileUploadDate', case when s.PrescriptionID IS NULL Then 0 Else 1 End IsSmartRxExists from Prescription.UserWiseFile a left join Prescription.UserWiseFolder b on a.UserID=b.UserID And a.FolderID=b.FolderID"
                        + " inner join Prescription.RegisteredPrescriptionInfo c on c.UserID = a.UserID and c.UniqueFileID = a.UniqueFileID"
                        + " left Join Prescription.SmartRXMaster s on s.PrescriptionID=c.UniqueFileID "
                        + " Where a.UserID=@UserID And a.FolderID=@FolderID";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = model.UserID });
            _inputParameters.Add(new Parameter { Name = "@FolderID", Type = DbType.String, Value = model.FolderID });
            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select UserWiseFile.ConvertToModel(row,filePath);
            return null;
        }

        public int DeleteFile(string fileId)
        {
            var query = new StringBuilder();
            query.Append("Delete from Prescription.UserWiseFile Where UniqueFileID=@UniqueFileID");            

            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@UniqueFileID", Type = DbType.String, Value = string.IsNullOrEmpty(fileId) ? (object)DBNull.Value : fileId });
           
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int UpdateSmartRxRequest(string prescriptionId)
        {
            var query = new StringBuilder();
            query.Append("UPDATE [Prescription].[UploadedPrescription] SET IsSmartRxRequested=1 Where PrescriptionID=@PrescriptionID");

            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = string.IsNullOrEmpty(prescriptionId) ? (object)DBNull.Value : prescriptionId });

            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int DeleteFolder(Int64 folderId)
        {
            var query = new StringBuilder();
            query.Append("Delete from Prescription.UserWiseFile Where FolderID=@FolderID");
            query.Append(" Delete from Prescription.UserWiseFolder Where FolderID=@FolderID");
            
            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@FolderID", Type = DbType.Int64, Value = folderId });

            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int MoveFileAcrossFolder(PrescriptionInfo model)
        {
            var query = new StringBuilder();
            query.Append("Update Prescription.UserWiseFile Set FolderID=@FolderID Where UniqueFileID=@UniqueFileID");
           
            _inputParameters.Clear();
            
            _inputParameters.Add(new Parameter { Name = "@FolderID", Type = DbType.String, Value = string.IsNullOrEmpty(model.FolderID) ? (object)DBNull.Value : model.FolderID });
            _inputParameters.Add(new Parameter { Name = "@UniqueFileID", Type = DbType.Int64, Value = model.UniqueFileID });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public IEnumerable<UserWiseAllFile> GetUserAllFileList(UserWiseFolder model, string filePath)
        {
            _query = "Select c.Caption,c.UploadedFileName,c.UniqueFileName,a.UniqueFileID,CONVERT(varchar(12), c.SetDate,103) 'FileUploadDate', c.Tag1, c.Tag2, c.Tag3, c.Tag4, c.Tag5, a.FolderID, case when s.PrescriptionID IS NULL Then 0 Else 1 End IsSmartRxExists from Prescription.UserWiseFile a left join Prescription.UserWiseFolder b on a.UserID=b.UserID And a.FolderID=b.FolderID "
                        + " inner join Prescription.RegisteredPrescriptionInfo c on c.UserID = a.UserID and c.UniqueFileID = a.UniqueFileID"
                        + " left Join Prescription.SmartRXMaster s on s.PrescriptionID=c.UniqueFileID "
                        + " Where a.UserID=@UserID";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = model.UserID });
           
            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select UserWiseAllFile.ConvertToModel(row,filePath);
            return null;
        }

        public PrescriptionInfo LoadTag(string fileId)
        {
            _query = "Select Tag1,Tag2,Tag3,Tag4,Tag5 from Prescription.RegisteredPrescriptionInfo Where UniqueFileID=@UniqueFileID";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UniqueFileID", Type = DbType.String, Value = fileId });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return PrescriptionInfo.ConvertToModel(dt.Rows[0]);
            return null;
        }

        public int InsertTag(PrescriptionInfo model)
        {
            var query = new StringBuilder();
            query.Append("Update Prescription.RegisteredPrescriptionInfo Set Tag1=@Tag1,Tag2=@Tag2,Tag3=@Tag3,Tag4=@Tag4,Tag5=@Tag5 Where UniqueFileID=@UniqueFileID");

            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@Tag1", Type = DbType.String, Value = string.IsNullOrEmpty(model.Tag1) ? (object)DBNull.Value : model.Tag1 });
            _inputParameters.Add(new Parameter { Name = "@Tag2", Type = DbType.String, Value = string.IsNullOrEmpty(model.Tag2) ? (object)DBNull.Value : model.Tag2 });
            _inputParameters.Add(new Parameter { Name = "@Tag3", Type = DbType.String, Value = string.IsNullOrEmpty(model.Tag3) ? (object)DBNull.Value : model.Tag3 });
            _inputParameters.Add(new Parameter { Name = "@Tag4", Type = DbType.String, Value = string.IsNullOrEmpty(model.Tag4) ? (object)DBNull.Value : model.Tag4 });
            _inputParameters.Add(new Parameter { Name = "@Tag5", Type = DbType.String, Value = string.IsNullOrEmpty(model.Tag5) ? (object)DBNull.Value : model.Tag5 });
            _inputParameters.Add(new Parameter { Name = "@UniqueFileID", Type = DbType.Int64, Value = model.UniqueFileID });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public SmartRXMaster GetSmartRXMaster(string fileName)
        {
            //_query = "Declare @PrescriptionID int,@UserID int select @PrescriptionID=UniqueFileID,@UserID=UserID From Prescription.RegisteredPrescriptionInfo Where UniqueFileName=@UniqueFileName Select * from Prescription.SmartRXMaster Where UserID=@UserID AND PrescriptionID=@PrescriptionID";
            _query = "Select * from Prescription.SmartRXMaster Where PrescriptionID=@UniqueFileName";
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UniqueFileName", Type = DbType.String, Value = fileName });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return SmartRXMaster.ConvertToModel(dt.Rows[0]);
            return null;
        }

        public IEnumerable<SmartRXMedicineDetails> GetSmartRXMedicineDetails(string fileName)
        {
            //_query = "Declare @PrescriptionID int,@UserID int select @PrescriptionID=UniqueFileID,@UserID=UserID From Prescription.RegisteredPrescriptionInfo Where UniqueFileName=@UniqueFileName Select * from Prescription.SmartRXMedicineDetails Where UserID=@UserID AND PrescriptionID=@PrescriptionID";
            _query = "Select * from Prescription.SmartRXMedicineDetails Where PrescriptionID=@UniqueFileName";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UniqueFileName", Type = DbType.String, Value = fileName });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select SmartRXMedicineDetails.ConvertToModel(row);
            return null;
        }

        public IEnumerable<SmartRXInvestigationDetails> GetSmartRXInvestigationDetails(string fileName)
        {
            //_query = "Declare @PrescriptionID int,@UserID int select @PrescriptionID=UniqueFileID,@UserID=UserID From Prescription.RegisteredPrescriptionInfo Where UniqueFileName=@UniqueFileName Select * from Prescription.SmartRXInvestigationDetails Where UserID=@UserID AND PrescriptionID=@PrescriptionID";
            _query = "Select * from Prescription.SmartRXInvestigationDetails Where PrescriptionID=@UniqueFileName";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UniqueFileName", Type = DbType.String, Value = fileName });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select SmartRXInvestigationDetails.ConvertToModel(row);
            return null;
        }
    }
}
