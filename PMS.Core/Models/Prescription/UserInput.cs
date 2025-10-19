using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace PMS.Core.Models.Prescription
{
    public class UserInput
    {
        public string PrescriptionID { get; set; }
        public string VisitFee { get; set; }
        public string TransportCost { get; set; }
        public string WaitingTime { get; set; }
        public string ConsultingTime { get; set; }
        public string Note { get; set; }

        public static UserInput ConvertToModel(DataRow row)
        {
            var model = new UserInput();
            model.PrescriptionID = Convert.ToString(row["PrescriptionID"]);
            model.VisitFee = row.Table.Columns.Contains("VisitFee") ? Convert.ToString(row["VisitFee"]) : "";
            model.TransportCost = Convert.ToString(row["TransportCost"]);
            model.WaitingTime = Convert.ToString(row["WaitingTime"]);
            model.ConsultingTime = row.Table.Columns.Contains("ConsultingTime") ? Convert.ToString(row["ConsultingTime"]) : "";
            model.Note = row.Table.Columns.Contains("Note") ? Convert.ToString(row["Note"]) : "";
            return model;
        }
    }
}
