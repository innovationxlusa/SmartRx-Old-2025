using PMS.Core.Data.Prescription.Interfaces;
using PMS.Core.Models.Prescription;
using PMS.Core.Utility.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace PMS.Core.Data.Prescription.Repositories
{
   public class PrescriptionInfoRepository : DataCommon, IPrescriptionInfoRepository
    {
        public PrescriptionInfoRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<PrescriptionInfo> GetAll()
        {
            var dt = _dbContext.GetDataTable("SELECT * FROM  Prescription.PrescriptionInfo Order By PrescriptionID");
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select PrescriptionInfo.ConvertToModel(row);
            return null;
        }

        public IEnumerable<PrescriptionInfo> GetAll(string MobileNo)
        {
            var dt = _dbContext.GetDataTable("SELECT * FROM  Prescription.PrescriptionInfo Where MobileNo=@MobileNo Order By PrescriptionID",_inputParameters);
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@MobileNo", Type = DbType.String, Value = string.IsNullOrEmpty(MobileNo) ? "%" : MobileNo });
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select PrescriptionInfo.ConvertToModel(row);
            return null;
        }

        public Int64 GetNewUniqueFileID()
        {
            _query = "SELECT Max(UniqueFileID) +1 UniqueFileID FROM  Prescription.UploadedFileSequence ";
            var value = _dbContext.GetSingleString(_query, _inputParameters);
            if (!string.IsNullOrEmpty(value))
                return Convert.ToInt64(value);
            return 0;
        }

        public int Create(PrescriptionInfo prescription)
        {
            var query = new StringBuilder();
            query.Append("INSERT INTO Prescription.PrescriptionInfo(MobileNo, Caption, UploadedFileName, UniqueFileID, SetDate, UserID)");
            query.Append("VALUES(@MobileNo, @Caption, @UploadedFileName, @UniqueFileID, GETDATE(), @UserId)");
            _inputParameters.Clear();
            
            _inputParameters.Add(new Parameter { Name = "@MobileNo", Type = DbType.String, Value = string.IsNullOrEmpty(prescription.MobileNo) ? (object)DBNull.Value : prescription.MobileNo });
            _inputParameters.Add(new Parameter { Name = "@Caption", Type = DbType.String, Value = string.IsNullOrEmpty(prescription.Caption) ? (object)DBNull.Value : prescription.Caption });
            _inputParameters.Add(new Parameter { Name = "@UploadedFileName", Type = DbType.String, Value = string.IsNullOrEmpty(prescription.UploadedFileName) ? (object)DBNull.Value : prescription.UploadedFileName });
            _inputParameters.Add(new Parameter { Name = "@UniqueFileID", Type = DbType.Int64, Value =  prescription.UniqueFileID });
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = "support" });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }
    }
}
