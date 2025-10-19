using PMS.Core.Data.Security.Interfaces;
using PMS.Core.Models.Prescription;
using PMS.Core.Models.Security;
using PMS.Core.Utility.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace PMS.Core.Data.Security.Repositories
{
    public class UserSignUpRepository : DataCommon, IUserSignUpRepository
    {
        public UserSignUpRepository(DbContext dbContext)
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
        public int Create(UserSignUp user)
        {
            var query = new StringBuilder();
            query.Append("INSERT INTO Security.Users(MobileNo,EmailAddress,UserFullName,Gender,MonthOfBirth,YearOfBirth,Password,PasswordSetDate,Status,IsGoogleSignIn, SetDate)");
            query.Append(" VALUES(@MobileNo,@EmailAddress,@UserFullName,@Gender,@MonthOfBirth,@YearOfBirth,@Password,GetDate(),@Status,@IsGoogleSignIn,GETDATE())");
            _inputParameters.Clear();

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

        public int AddUserFolder(UserWiseFolder model, UserSignUp signupModel)
        {
            var query = new StringBuilder();
            query.Append("Declare @UserID bigint; Select @UserID=UserID From Security.Users Where MobileNo=@MobileNo INSERT INTO Prescription.UserWiseFolder(FolderName, Description, UserID, SetDate)");
            query.Append(" VALUES(@FolderName, @Description, @UserID, GETDATE())");
            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@FolderName", Type = DbType.String, Value = string.IsNullOrEmpty(model.FolderName) ? (object)DBNull.Value : model.FolderName });
            _inputParameters.Add(new Parameter { Name = "@Description", Type = DbType.String, Value = string.IsNullOrEmpty(model.Description) ? (object)DBNull.Value : model.Description });
            _inputParameters.Add(new Parameter { Name = "@MobileNo", Type = DbType.String, Value = string.IsNullOrEmpty(signupModel.MobileNo) ? (object)DBNull.Value : signupModel.MobileNo });

            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }
        public UserSignUp ValidateOTP(UserSignUp user)
        {
            var query = new StringBuilder();
            query.Append("SELECT * FROM Security.Users WHERE MobileNo=@MobileNo AND Password=@Password");

            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@MobileNo", Type = DbType.String, Value = string.IsNullOrEmpty(user.MobileNo) ? (object)DBNull.Value : user.MobileNo });
            _inputParameters.Add(new Parameter { Name = "@Password", Type = DbType.String, Value = string.IsNullOrEmpty(user.Password) ? (object)DBNull.Value : user.Password });

            var dt = _dbContext.GetDataTable(query.ToString(), _inputParameters);
            if (dt.Rows.Count > 0)
                return UserSignUp.ConvertToModel(dt.Rows[0]);
            return null;
        }

        public int ActivateUser(UserSignUp user)
        {
            var query = new StringBuilder();
            query.Append("UPDATE SECURITY.USERS SET Status=1 WHERE MobileNo=@MobileNo");

            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@MobileNo", Type = DbType.String, Value = string.IsNullOrEmpty(user.MobileNo) ? (object)DBNull.Value : user.MobileNo });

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

        public int UpdateProfile(UserSignUp user)
        {
            var query = new StringBuilder();
            query.Append("Update Security.Users Set MobileNo=@MobileNo,EmailAddress=@EmailAddress,UserFullName=@UserFullName,Gender=@Gender,MonthOfBirth=@MonthOfBirth,YearOfBirth=@YearOfBirth,SetDate=GETDATE() ");
            query.Append(" Where UserID=@UserID");
            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.Int64, Value = user.UserID });
            _inputParameters.Add(new Parameter { Name = "@MobileNo", Type = DbType.String, Value = string.IsNullOrEmpty(user.MobileNo) ? (object)DBNull.Value : user.MobileNo });
            _inputParameters.Add(new Parameter { Name = "@EmailAddress", Type = DbType.String, Value = string.IsNullOrEmpty(user.EmailAddress) ? (object)DBNull.Value : user.EmailAddress });
            _inputParameters.Add(new Parameter { Name = "@UserFullName", Type = DbType.String, Value = string.IsNullOrEmpty(user.UserFullName) ? (object)DBNull.Value : user.UserFullName });
            _inputParameters.Add(new Parameter { Name = "@Gender", Type = DbType.String, Value = string.IsNullOrEmpty(user.Gender) ? (object)DBNull.Value : user.Gender });
            _inputParameters.Add(new Parameter { Name = "@MonthOfBirth", Type = DbType.String, Value = string.IsNullOrEmpty(user.MonthOfBirth) ? (object)DBNull.Value : user.MonthOfBirth });
            _inputParameters.Add(new Parameter { Name = "@YearOfBirth", Type = DbType.String, Value = string.IsNullOrEmpty(user.YearOfBirth) ? (object)DBNull.Value : user.YearOfBirth });

            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }
    }
}
