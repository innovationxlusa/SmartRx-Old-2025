using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace PMS.Core.Models.Prescription
{
    public class DiagonosticTestCenter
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
        public string MobileNo { get; set; }
        public string PhoneNo { get; set; }
        public string WebAddress { get; set; }

        public static DiagonosticTestCenter ConvertToModel(DataRow row)
        {
            var model = new DiagonosticTestCenter();
            model.CompanyID = Convert.ToString(row["CompanyID"]);
            model.CenterID = row.Table.Columns.Contains("CenterID") ? Convert.ToString(row["CenterID"]) : "";
            model.CenterName = Convert.ToString(row["CenterName"]);
            model.ShortName = row.Table.Columns.Contains("ShortName") ? Convert.ToString(row["ShortName"]) : "";
            model.Address = row.Table.Columns.Contains("Address") ? Convert.ToString(row["Address"]) : "";
            model.Area = row.Table.Columns.Contains("Area") ? Convert.ToString(row["Area"]) : "";
            model.Thana = row.Table.Columns.Contains("Thana") ? Convert.ToString(row["Thana"]) : "";
            model.District = row.Table.Columns.Contains("District") ? Convert.ToString(row["District"]) : "";
            model.Remarks = row.Table.Columns.Contains("Remarks") ? Convert.ToString(row["Remarks"]) : "";
            model.MobileNo = row.Table.Columns.Contains("MobileNo") ? Convert.ToString(row["MobileNo"]) : "";
            model.PhoneNo = row.Table.Columns.Contains("PhoneNo") ? Convert.ToString(row["PhoneNo"]) : "";
            model.WebAddress = row.Table.Columns.Contains("WebAddress") ? Convert.ToString(row["WebAddress"]) : "";
            return model;
        }
    }
}
