using PMS.Core.Data.Prescription.Interfaces;
using PMS.Core.Models.Prescription;
using PMS.Core.Utility.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace PMS.Core.Data.Prescription.Repositories
{
  public  class UnregisteredUserPrescriptionInfoRepository : DataCommon, IUnregisteredUserPrescriptionInfoRepository
    {
        public UnregisteredUserPrescriptionInfoRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Int64 GetNewUniqueFileID()
        {
            _query = "SELECT IsNULL(Max(UniqueFileID),0) +1 UniqueFileID FROM  Prescription.UploadedFileSequence ";

            var value = _dbContext.GetSingleString(_query);
            if (!string.IsNullOrEmpty(value))
                return Convert.ToInt64(value);
            return 0;
        }

        public int CreateFileSequence(Int64 uniqueFileId,string filePath)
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
            query.Append("INSERT INTO Prescription.UnregisteredPrescriptionInfo(MobileNo, Caption, UploadedFileName, UniqueFileID,UniqueFileName,Status,FIlePath,SetDate, UserID)");
            query.Append("VALUES(@MobileNo, @Caption, @UploadedFileName, @UniqueFileID,@UniqueFileName,@Status,@FIlePath,GETDATE(), @UserId)");
            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@MobileNo", Type = DbType.String, Value = string.IsNullOrEmpty(prescription.MobileNo) ? (object)DBNull.Value : prescription.MobileNo });
            _inputParameters.Add(new Parameter { Name = "@Caption", Type = DbType.String, Value = string.IsNullOrEmpty(prescription.Caption) ? (object)DBNull.Value : prescription.Caption });
            _inputParameters.Add(new Parameter { Name = "@UploadedFileName", Type = DbType.String, Value = string.IsNullOrEmpty(prescription.UploadedFileName) ? (object)DBNull.Value : prescription.UploadedFileName });
            _inputParameters.Add(new Parameter { Name = "@UniqueFileID", Type = DbType.Int64, Value = prescription.UniqueFileID });
            _inputParameters.Add(new Parameter { Name = "@UniqueFileName", Type = DbType.String, Value = string.IsNullOrEmpty(prescription.UniqueFileName) ? (object)DBNull.Value : prescription.UniqueFileName });
            _inputParameters.Add(new Parameter { Name = "@Status", Type = DbType.Int32, Value = prescription.Status });
            _inputParameters.Add(new Parameter { Name = "@FIlePath", Type = DbType.String, Value = string.IsNullOrEmpty(prescription.FIlePath) ? (object)DBNull.Value : prescription.FIlePath });
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = "Un-reg User" });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }
    }
}
