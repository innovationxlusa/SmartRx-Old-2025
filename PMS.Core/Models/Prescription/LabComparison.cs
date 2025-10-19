using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace PMS.Core.Models.Prescription
{
    public class LabComparison
    {
        public string CompanyID { get; set; }
        public string CenterID { get; set; }
        public string CenterName { get; set; }
        public string ShortName { get; set; }
        public string Address { get; set; }
        public string Area { get; set; }
        public string Thana { get; set; }
        public string District { get; set; }
        public string Remarks { get; set; }
        public string YearEstablished { get; set; }
        public string Rating { get; set; }
        public string TestID { get; set; }
        public string TestName { get; set; }
        public string Price { get; set; }
        public bool IsFavourite { get; set; }
        public bool IsNotFavourite { get; set; }
        public bool IsMinimum { get; set; }

        public static LabComparison ConvertToModel(DataRow row)
        {
            var model = new LabComparison();
            model.CenterID = row.Table.Columns.Contains("CenterID") ? Convert.ToString(row["CenterID"]) : "";
            model.CenterName = Convert.ToString(row["CenterName"]);
            model.ShortName = row.Table.Columns.Contains("ShortName") ? Convert.ToString(row["ShortName"]) : "";
            model.Address = row.Table.Columns.Contains("Address") ? Convert.ToString(row["Address"]) : "";
            model.Area = row.Table.Columns.Contains("Area") ? Convert.ToString(row["Area"]) : "";
            model.Thana = row.Table.Columns.Contains("Thana") ? Convert.ToString(row["Thana"]) : "";
            model.District = row.Table.Columns.Contains("District") ? Convert.ToString(row["District"]) : "";
            model.Remarks = row.Table.Columns.Contains("Remarks") ? Convert.ToString(row["Remarks"]) : "";
            model.YearEstablished = row.Table.Columns.Contains("YearEstablished") ? Convert.ToString(row["YearEstablished"]) : "";
            model.Rating = row.Table.Columns.Contains("Rating") ? Convert.ToString(row["Rating"]) : "";
            model.TestID = row.Table.Columns.Contains("TestID") ? Convert.ToString(row["TestID"]) : "";
            model.TestName = row.Table.Columns.Contains("TestName") ? Convert.ToString(row["TestName"]) : "";
            model.Price = row.Table.Columns.Contains("Price") ? Convert.ToString(row["Price"]) : "";
            model.IsFavourite = row.Table.Columns.Contains("IsFavourite") ? Convert.ToBoolean(row["IsFavourite"]) : false;
            model.IsNotFavourite = row.Table.Columns.Contains("IsNotFavourite") ? Convert.ToBoolean(row["IsNotFavourite"]) : false;
            model.IsMinimum = row.Table.Columns.Contains("IsMinimum") ? Convert.ToBoolean(row["IsMinimum"]) : false;
            return model;
        }
    }
}
