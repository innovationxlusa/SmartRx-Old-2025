using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace PMS.Core.Models.Prescription
{
    public class Visits
    {
        public string CompanyID { get; set; }
        public string PrescriptionID { get; set; }
        public string PatientID { get; set; }
        public string PatientName { get; set; }
        public string DoctorsName { get; set; }
        public string Specialization { get; set; }
        public string ChemberName { get; set; }
        public string DateOfVisit { get; set; }

        public static Visits ConvertToModel(DataRow row)
        {
            var model = new Visits();
            model.CompanyID = Convert.ToString(row["CompanyID"]);
            model.PrescriptionID = row.Table.Columns.Contains("PrescriptionID") ? Convert.ToString(row["PrescriptionID"]) : "";
            model.PatientID = row.Table.Columns.Contains("PatientID") ? Convert.ToString(row["PatientID"]) : "";
            model.PatientName = row.Table.Columns.Contains("PatientName") ? Convert.ToString(row["PatientName"]) : "";
            model.DoctorsName = Convert.ToString(row["DoctorName"]);
            model.Specialization = Convert.ToString(row["Specialization"]);
            model.ChemberName = row.Table.Columns.Contains("ChemberName") ? Convert.ToString(row["ChemberName"]) : "";
            model.DateOfVisit = string.IsNullOrEmpty(Convert.ToString(row["DateOfVisit"])) ? Convert.ToString(row["DateOfVisit"]) : Convert.ToString(row["DateOfVisit"]).Substring(0, 10);
            return model;
        }
    }
}
