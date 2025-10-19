using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace PMS.Core.Models.Common
{
    public class CommonModel
    {
        public string CompanyID { get; set; }
        public string UserID { get; set; }
        public string PrescriptionID { get; set; }
        public string CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string ActivityID { get; set; }
        public string ActivityName { get; set; }
        public decimal ActivityPoint { get; set; }
        public bool IsDeduction { get; set; }
        public string Remarks { get; set; }
        public string SetDate { get; set; }

        public static CommonModel ConvertToUserPoint(DataRow row)
        {
            var model = new CommonModel();
            model.CategoryID = row.Table.Columns.Contains("CategoryID") ? Convert.ToString(row["CategoryID"]) : "";
            model.CategoryName = row.Table.Columns.Contains("CategoryName") ? Convert.ToString(row["CategoryName"]) : "";
            model.ActivityID = row.Table.Columns.Contains("ActivityID") ? Convert.ToString(row["ActivityID"]) : "";
            model.ActivityName = row.Table.Columns.Contains("ActivityName") ? Convert.ToString(row["ActivityName"]) : "";
            model.ActivityPoint = row.Table.Columns.Contains("ActivityPoint") ? Convert.ToDecimal(row["ActivityPoint"]) : 0;
            model.IsDeduction = row.Table.Columns.Contains("IsDeduction") ? Convert.ToBoolean(row["IsDeduction"]) : false;
            model.Remarks = row.Table.Columns.Contains("Remarks") ? Convert.ToString(row["Remarks"]) : "";
            model.SetDate = string.IsNullOrEmpty(Convert.ToString(row["SetDate"])) ? Convert.ToString(row["SetDate"]) : Convert.ToString(row["SetDate"]).Substring(0, 11);
            return model;
        }
    }
}
