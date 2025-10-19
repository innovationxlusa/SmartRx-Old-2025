using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace PMS.Core.Models.Security
{
   public class UserSignUp
    {
        public Int64 UserID { get; set; }
        public string GoogleLoginID { get; set; }
        public string UserFullName { get; set; }
        public string MobileNo { get; set; }
        public string Gender { get; set; }
        public string MonthOfBirth { get; set; }
        public string YearOfBirth { get; set; }
        public string Password { get; set; }
        public string PasswordSetDate { get; set; }
        public int Status { get; set; }
        public string EmailAddress { get; set; }
        public bool IsGoogleSignIn { get; set; }
        public string FileCount { get; set; }
        public string FolderCount { get; set; }
        public string SmartRXCount { get; set; }
        public string ActivityPoints { get; set; }

        public static UserSignUp ConvertToModel(DataRow row)
        {
            var model = new UserSignUp();

            model.UserID = row.Table.Columns.Contains("UserID") ? Convert.ToInt64(row["UserID"]) : 0;
            model.GoogleLoginID = row.Table.Columns.Contains("GoogleLoginID") ? Convert.ToString(row["GoogleLoginID"]) : "";
            model.UserFullName = row.Table.Columns.Contains("UserFullName") ? Convert.ToString(row["UserFullName"]) : "";
            model.MobileNo = row.Table.Columns.Contains("MobileNo") ? Convert.ToString(row["MobileNo"]) : "";
            model.Gender = row.Table.Columns.Contains("Gender") ? Convert.ToString(row["Gender"]) : "";
            model.MonthOfBirth = row.Table.Columns.Contains("MonthOfBirth") ? Convert.ToString(row["MonthOfBirth"]) : "";
            model.YearOfBirth = row.Table.Columns.Contains("YearOfBirth") ? Convert.ToString(row["YearOfBirth"]) : "";
            model.Password = row.Table.Columns.Contains("Password") ? Convert.ToString(row["Password"]) : ""; 
            model.PasswordSetDate= row.Table.Columns.Contains("PasswordSetDate") ? Convert.ToString(row["PasswordSetDate"]) : "";
            model.Status = row.Table.Columns.Contains("Status") ? Convert.ToInt32(row["Status"]) : 0;
            model.EmailAddress = row.Table.Columns.Contains("EmailAddress") ? Convert.ToString(row["EmailAddress"]) : "";
            model.FileCount = row.Table.Columns.Contains("FileCount") ? Convert.ToString(row["FileCount"]) : "";
            model.FolderCount = row.Table.Columns.Contains("FolderCount") ? Convert.ToString(row["FolderCount"]) : "";
            model.SmartRXCount = row.Table.Columns.Contains("SmartRXCount") ? Convert.ToString(row["SmartRXCount"]) : "";
            model.ActivityPoints = row.Table.Columns.Contains("ActivityPoints") ? Convert.ToString(row["ActivityPoints"]) : "";

            return model;

        }
    }
}
