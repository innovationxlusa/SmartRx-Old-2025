using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace PMS.Core.Models.Prescription
{
    public class Doctor
    {
        public string CompanyID { get; set; }
        public string DoctorID { get; set; }
        public string DoctorsName { get; set; }
        public string Specialization { get; set; }
        public string ChemberName { get; set; }
        public string PatientID { get; set; }

        public static Doctor ConvertToModel(DataRow row)
        {
            var model = new Doctor();
            model.CompanyID = Convert.ToString(row["CompanyID"]);
            model.DoctorID = row.Table.Columns.Contains("DoctorID") ? Convert.ToString(row["DoctorID"]) : "";
            model.DoctorsName = Convert.ToString(row["DoctorName"]);
            model.Specialization = Convert.ToString(row["Specialization"]);
            model.ChemberName = row.Table.Columns.Contains("ChemberName") ? Convert.ToString(row["ChemberName"]) : "";
            model.PatientID = row.Table.Columns.Contains("PatientID") ? Convert.ToString(row["PatientID"]) : "";
            return model;
        }
    }
}
