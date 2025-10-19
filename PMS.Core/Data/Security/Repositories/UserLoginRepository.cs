using PMS.Core.Data.Security.Interfaces;
using PMS.Core.Models.Common;
using PMS.Core.Models.Security;
using PMS.Core.Utility.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Linq;

namespace PMS.Core.Data.Security.Repositories
{
    public class UserLoginRepository : DataCommon, IUserLoginRepository
    {
        public UserLoginRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public UserSignUp Get(string mobileNo)
        {
            _query = "SELECT * FROM  Security.Users Where MobileNo=@MobileNo";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@MobileNo", Type = DbType.String, Value = mobileNo });
            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return UserSignUp.ConvertToModel(dt.Rows[0]);
            return null;
        }

        public UserSignUp GetProfileDetails(int userId)
        {
            var query = new StringBuilder();
            query.Append("SELECT u.*,ISNULL(fi.FileCount,0) FileCount,ISNULL(fo.FolderCount,0) FolderCount,ISNULL(sf.SmartRXCount,0) SmartRXCount,ISNULL(ar.ActivityPoints,0) ActivityPoints FROM  Security.Users u ");
            query.Append("Left Join (Select UserID,Count(UniqueFileID) FileCount From [Prescription].[UserWiseFile] Group By UserID) fi on fi.UserID=u.UserID ");
            query.Append("Left Join (Select UserID,Count(FolderID) FolderCount From [Prescription].[UserWiseFolder] Group By UserID) fo on fo.UserID=u.UserID ");
            query.Append("Left Join (Select UserID,Count(FolderID) SmartRXCount From [Prescription].[SmartView_UserWiseFile] Group By UserID) sf on sf.UserID=u.UserID ");
            query.Append("Left Join (Select UserID,SUM(Case When IsDeduction=0 Then ActivityPoints Else ActivityPoints*(-1) End) ActivityPoints From [Configuration].[UserActivityRewards] Group By UserID) ar on ar.UserID=u.UserID ");
            query.Append("Where u.UserID=@UserID");
            
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.Int64, Value = userId });
            var dt = _dbContext.GetDataTable(query.ToString(), _inputParameters);
            if (dt.Rows.Count > 0)
                return UserSignUp.ConvertToModel(dt.Rows[0]);
            return null;
        }

        public IEnumerable<CommonModel> GetActivityRewards(string userId)
        {
            var query = new StringBuilder();
            query.Append("Select r.UserID,r.PrescriptionID,r.CategoryID,r.ActivityID,a.ActivityName,Case When r.IsDeduction=0 Then r.ActivityPoints Else r.ActivityPoints*(-1) End ActivityPoint,r.IsDeduction,r.Remarks,REPLACE(CONVERT(CHAR(11), r.SetDate, 106),' ','-') SetDate From [Configuration].[UserActivityRewards] r ");
            query.Append("Inner Join [Configuration].[UserActivity] a on a.ActivityID=r.ActivityID ");
            query.Append("Where r.UserID=@UserID ");
            query.Append("Order By r.SetDate DESC");

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = userId });
            var dt = _dbContext.GetDataTable(query.ToString(), _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select CommonModel.ConvertToUserPoint(row);
            return null;
        }

        public UserSignUp GetGoogleUser(string userId)
        {
            _query = "SELECT * FROM  Security.Users Where GoogleLoginID=@UserID";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = userId });
            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return UserSignUp.ConvertToModel(dt.Rows[0]);
            return null;
        }

        public int UpdatePassword(string mobileNo, string password)
        {
            var query = new StringBuilder();
            query.Append("Update Security.Users Set Password=@Password Where MobileNo=@MobileNo");
            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@MobileNo", Type = DbType.String, Value = mobileNo });
            _inputParameters.Add(new Parameter { Name = "@Password", Type = DbType.String, Value = password });

            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int UserSignUpForGoogleLogIn(UserSignUp user)
        {
            var query = new StringBuilder();
            query.Append("INSERT INTO Security.Users(GoogleLoginID,MobileNo,EmailAddress,UserFullName,Gender,MonthOfBirth,YearOfBirth,Password,PasswordSetDate,Status,IsGoogleSignIn, SetDate)");
            query.Append(" VALUES(@GoogleLoginID,@MobileNo,@EmailAddress,@UserFullName,@Gender,@MonthOfBirth,@YearOfBirth,@Password,GetDate(),@Status,@IsGoogleSignIn,GETDATE())");
            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@GoogleLoginID", Type = DbType.String, Value = string.IsNullOrEmpty(user.GoogleLoginID) ? (object)DBNull.Value : user.GoogleLoginID });
            _inputParameters.Add(new Parameter { Name = "@MobileNo", Type = DbType.String, Value = string.IsNullOrEmpty(user.MobileNo) ? (object)DBNull.Value : user.MobileNo });
            _inputParameters.Add(new Parameter { Name = "@EmailAddress", Type = DbType.String, Value = string.IsNullOrEmpty(user.EmailAddress) ? (object)DBNull.Value : user.EmailAddress });
            _inputParameters.Add(new Parameter { Name = "@UserFullName", Type = DbType.String, Value = string.IsNullOrEmpty(user.UserFullName) ? (object)DBNull.Value : user.UserFullName });
            _inputParameters.Add(new Parameter { Name = "@Gender", Type = DbType.String, Value = string.IsNullOrEmpty(user.Gender) ? (object)DBNull.Value : user.Gender });
            _inputParameters.Add(new Parameter { Name = "@MonthOfBirth", Type = DbType.String, Value = string.IsNullOrEmpty(user.MonthOfBirth) ? (object)DBNull.Value : user.MonthOfBirth });
            _inputParameters.Add(new Parameter { Name = "@YearOfBirth", Type = DbType.String, Value = string.IsNullOrEmpty(user.YearOfBirth) ? (object)DBNull.Value : user.YearOfBirth });
            _inputParameters.Add(new Parameter { Name = "@Password", Type = DbType.String, Value = string.IsNullOrEmpty(user.Password) ? (object)DBNull.Value : user.Password });
            _inputParameters.Add(new Parameter { Name = "@Status", Type = DbType.Int32, Value = user.Status });
            _inputParameters.Add(new Parameter { Name = "@IsGoogleSignIn", Type = DbType.Boolean, Value = user.IsGoogleSignIn });

            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }
    }
}
