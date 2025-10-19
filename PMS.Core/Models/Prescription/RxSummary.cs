using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace PMS.Core.Models.Prescription
{
    public class RxSummary
    {
        public bool IsVitalStatisticsExists { get; set; }
        public string NoOfVitalStatistics { get; set; }
        public bool IsMedicineExists { get; set; }
        public string NoOfMedicine { get; set; }
        public bool IsLabInvestigationExists { get; set; }
        public string NoOfLabInvestigation { get; set; }
        public bool IsAdviceExists { get; set; }
        public string VisitFee { get; set; }
        public bool IsFavouritesExists { get; set; }
        public string TransportCost { get; set; }
        public string Note { get; set; }
        public string WaitingTime { get; set; }
        public string ConsultingTime { get; set; }
        public string TotalMedicineCost { get; set; }
        public string TotalLabCost { get; set; }

        public static RxSummary ConvertToModel(DataRow row)
        {
            var model = new RxSummary();
            model.IsVitalStatisticsExists = row.Table.Columns.Contains("IsVitalStatisticsExists") ? Convert.ToBoolean(row["IsVitalStatisticsExists"]) : false;
            model.NoOfVitalStatistics = row.Table.Columns.Contains("NoOfVitalStatistics") ? Convert.ToString(row["NoOfVitalStatistics"]) : "";
            model.IsMedicineExists = row.Table.Columns.Contains("IsMedicineExists") ? Convert.ToBoolean(row["IsMedicineExists"]) : false;
            model.NoOfMedicine = row.Table.Columns.Contains("NoOfMedicine") ? Convert.ToString(row["NoOfMedicine"]) : "";
            model.IsLabInvestigationExists = row.Table.Columns.Contains("IsLabInvestigationExists") ? Convert.ToBoolean(row["IsLabInvestigationExists"]) : false;
            model.NoOfLabInvestigation = row.Table.Columns.Contains("NoOfLabInvestigation") ? Convert.ToString(row["NoOfLabInvestigation"]) : "";
            model.IsAdviceExists = row.Table.Columns.Contains("IsAdviceExists") ? Convert.ToBoolean(row["IsAdviceExists"]) : false;
            model.IsFavouritesExists = row.Table.Columns.Contains("IsFavouritesExists") ? Convert.ToBoolean(row["IsFavouritesExists"]) : false;
            model.VisitFee = row.Table.Columns.Contains("VisitFee") ? Convert.ToString(row["VisitFee"]) : "";
            model.TransportCost = row.Table.Columns.Contains("TransportCost") ? Convert.ToString(row["TransportCost"]) : "";
            model.Note = row.Table.Columns.Contains("Note") ? Convert.ToString(row["Note"]) : "";
            model.WaitingTime = row.Table.Columns.Contains("WaitingTime") ? Convert.ToString(row["WaitingTime"]) : "";
            model.ConsultingTime = row.Table.Columns.Contains("ConsultingTime") ? Convert.ToString(row["ConsultingTime"]) : "";
            model.TotalMedicineCost = row.Table.Columns.Contains("TotalMedicineCost") ? Convert.ToString(row["TotalMedicineCost"]) : "";
            model.TotalLabCost = row.Table.Columns.Contains("TotalLabCost") ? Convert.ToString(row["TotalLabCost"]) : "";
            return model;
        }
    }
}
