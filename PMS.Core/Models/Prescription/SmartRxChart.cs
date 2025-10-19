using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace PMS.Core.Models.Prescription
{
    public class SmartRxChart
    {
        public string PrescriptionID { get; set; }
        public decimal Medicine { get; set; }
        public decimal Lab { get; set; }
        public decimal Visit { get; set; }
        public decimal Transport { get; set; }
        public decimal Total { get; set; }
        public static SmartRxChart ConvertToModel(DataRow row)
        {
            var model = new SmartRxChart();
            model.PrescriptionID = row.Table.Columns.Contains("PrescriptionID") ? Convert.ToString(row["PrescriptionID"]) : "";
            model.Medicine = row.Table.Columns.Contains("Medicine") ? Convert.ToDecimal(row["Medicine"]) : 0;
            model.Lab = row.Table.Columns.Contains("Lab") ? Convert.ToDecimal(row["Lab"]) : 0;
            model.Transport = row.Table.Columns.Contains("Transport") ? Convert.ToDecimal(row["Transport"]) : 0;
            model.Visit = row.Table.Columns.Contains("Visit") ? Convert.ToDecimal(row["Visit"]) : 0;
            model.Total = row.Table.Columns.Contains("Total") ? Convert.ToDecimal(row["Total"]) : 0;
            return model;
        }
    }
}
