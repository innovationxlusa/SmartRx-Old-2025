using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace PMS.Core.Models.Prescription
{
   public class UserWiseFolder
    {
        public string FolderID { get; set; }
        public string FolderName { get; set; }
        public string Description { get; set; }
        public string UserID { get; set; }
        public string SetDate { get; set; }        

        public static UserWiseFolder ConvertToModel(DataRow row)
        {
            var model = new UserWiseFolder();

            model.FolderID =row.Table.Columns.Contains("FolderID")? Convert.ToString(row["FolderID"]):"";
            model.FolderName = row.Table.Columns.Contains("FolderName") ? Convert.ToString(row["FolderName"]):"";
            model.Description = row.Table.Columns.Contains("Description") ? Convert.ToString(row["Description"]):"";
            model.UserID = row.Table.Columns.Contains("UserID") ? Convert.ToString(row["UserID"]):"";
            model.SetDate = row.Table.Columns.Contains("SetDate") ? Convert.ToString(row["SetDate"]):"";            

            return model;

        }
    }
}
