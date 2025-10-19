using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace PMS.Core.Models.Prescription
{
    public class SmartRxConfiguration
    {
        public bool IsPatientExists { get; set; }
        public bool IsDoctorExists { get; set; }
        public bool IsAdviceExists { get; set; }
        public bool IsVitalExists { get; set; }
        public bool IsMedicineExists { get; set; }
        public bool IsInvestigationExists { get; set; }
        public bool IsFavouriteExists { get; set; }

        public static SmartRxConfiguration ConvertToModel(DataRow row)
        {
            var model = new SmartRxConfiguration();
            model.IsPatientExists = row.Table.Columns.Contains("IsPatientExists") ? Convert.ToBoolean(row["IsPatientExists"]) : false;
            model.IsDoctorExists = row.Table.Columns.Contains("IsDoctorExists") ? Convert.ToBoolean(row["IsDoctorExists"]) : false;
            model.IsAdviceExists = row.Table.Columns.Contains("IsAdviceExists") ? Convert.ToBoolean(row["IsAdviceExists"]) : false;
            model.IsVitalExists = row.Table.Columns.Contains("IsVitalExists") ? Convert.ToBoolean(row["IsVitalExists"]) : false;
            model.IsMedicineExists = row.Table.Columns.Contains("IsMedicineExists") ? Convert.ToBoolean(row["IsMedicineExists"]) : false;
            model.IsInvestigationExists = row.Table.Columns.Contains("IsInvestigationExists") ? Convert.ToBoolean(row["IsInvestigationExists"]) : false;
            model.IsFavouriteExists = row.Table.Columns.Contains("IsFavouriteExists") ? Convert.ToBoolean(row["IsFavouriteExists"]) : false;
            return model;
        }
    }
}
