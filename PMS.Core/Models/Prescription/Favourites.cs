using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace PMS.Core.Models.Prescription
{
    public class Favourites
    {
        public string PrescriptionID { get; set; }
        public string FavouriteCategory { get; set; }
        public string ProductID { get; set; }
        public string ProductName { get; set; }
        public string CenterID { get; set; }
        public string CenterName { get; set; }
        public string DoctorID { get; set; }
        public string DoctorName { get; set; }
        public string TestID { get; set; }
        public string TestName { get; set; }
        public string Remarks { get; set; }


        public static Favourites ConvertToModel(DataRow row)
        {
            var model = new Favourites();
            model.PrescriptionID = Convert.ToString(row["PrescriptionID"]);
            model.FavouriteCategory = Convert.ToString(row["FavouriteCategory"]);
            model.ProductID = row.Table.Columns.Contains("ProductID") ? Convert.ToString(row["ProductID"]) : "";
            model.ProductName = row.Table.Columns.Contains("ProductName") ? Convert.ToString(row["ProductName"]) : "";
            model.CenterID = row.Table.Columns.Contains("CenterID") ? Convert.ToString(row["CenterID"]) : "";
            model.CenterName = row.Table.Columns.Contains("CenterName") ? Convert.ToString(row["CenterName"]) : "";
            model.DoctorID = row.Table.Columns.Contains("DoctorID") ? Convert.ToString(row["DoctorID"]) : "";
            model.DoctorName = row.Table.Columns.Contains("DoctorName") ? Convert.ToString(row["DoctorName"]) : "";
            model.TestID = row.Table.Columns.Contains("TestID") ? Convert.ToString(row["TestID"]) : "";
            model.TestName = row.Table.Columns.Contains("TestName") ? Convert.ToString(row["TestName"]) : "";
            model.Remarks = row.Table.Columns.Contains("Remarks") ? Convert.ToString(row["Remarks"]) : "";

            return model;
        }
    }
}
