using PMS.Core.Data.Common.Interfaces;
using PMS.Core.Models.Common;
using PMS.Core.Utility.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Linq;

namespace PMS.Core.Data.Common.Repositories
{
    public class CommonRepository: DataCommon, ICommonRepository
    {
        public CommonRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int CreateAwardLog(string userId, string prescriptionId, string activityId, string remarks)
        {
            var query = new StringBuilder();
            query.Append("EXEC [Configuration].[InsertUserActivityRewards] @UserID,@PrescriptionID,@ActivityID,@Remarks");
            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = string.IsNullOrEmpty(userId) ? (object)DBNull.Value : userId });
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = string.IsNullOrEmpty(prescriptionId) ? (object)DBNull.Value : prescriptionId });
            _inputParameters.Add(new Parameter { Name = "@ActivityID", Type = DbType.String, Value = string.IsNullOrEmpty(activityId) ? (object)DBNull.Value : activityId });
            _inputParameters.Add(new Parameter { Name = "@Remarks", Type = DbType.String, Value = string.IsNullOrEmpty(remarks) ? (object)DBNull.Value : remarks });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public IEnumerable<CommonModel> GetAll(string userId, string prescriptionId)
        {
            var dt = _dbContext.GetDataTable("SELECT * FROM  Prescription.PrescriptionInfo Where MobileNo=@MobileNo Order By PrescriptionID", _inputParameters);
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = string.IsNullOrEmpty(userId) ? (object)DBNull.Value : userId });
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = string.IsNullOrEmpty(prescriptionId) ? (object)DBNull.Value : prescriptionId });
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select CommonModel.ConvertToUserPoint(row);
            return null;
        }
    }
}
