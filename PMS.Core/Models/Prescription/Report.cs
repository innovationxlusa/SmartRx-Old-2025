using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace PMS.Core.Models.Prescription
{
    public class Report
    {
        public string PrescriptionID { get; set; }
        public string UserID { get; set; }
        public string Screen { get; set; }
        public string ReportText { get; set; }

        public static Report ConvertToModel(DataRow row)
        {
            var model = new Report();

            model.PrescriptionID = row.Table.Columns.Contains("PrescriptionID") ? Convert.ToString(row["PrescriptionID"]) : "";
            model.UserID = row.Table.Columns.Contains("UserID") ? Convert.ToString(row["UserID"]) : "";
            model.Screen = row.Table.Columns.Contains("Screen") ? Convert.ToString(row["Screen"]) : "";
            model.ReportText = row.Table.Columns.Contains("ReportText") ? Convert.ToString(row["ReportText"]) : "";
            return model;

        }
    }
}
