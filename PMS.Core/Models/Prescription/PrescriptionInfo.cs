using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace PMS.Core.Models.Prescription
{
    public class PrescriptionInfo
    {
        public Int64 PrescriptionID { get; set; }
        public string UserID { get; set; }
        public string MobileNo { get; set; }
        public string Caption { get; set; }
        public string UploadedFileName { get; set; }
        public Int64 UniqueFileID { get; set; }
        public string UniqueFileName { get; set; }
        public string FIlePath { get; set; }
        public string FolderID { get; set; }
        public int Status { get; set; }
        public string Tag1 { get; set; }
        public string Tag2 { get; set; }
        public string Tag3 { get; set; }
        public string Tag4 { get; set; }
        public string Tag5 { get; set; }
        public string SetDate { get; set; }

        public static PrescriptionInfo ConvertToModel(DataRow row)
        {
            var model = new PrescriptionInfo();

            model.PrescriptionID = row.Table.Columns.Contains("PrescriptionID") ? Convert.ToInt64(row["PrescriptionID"]) : 0;
            model.UserID = row.Table.Columns.Contains("UserID") ? Convert.ToString(row["UserID"]) : "";
            model.MobileNo = row.Table.Columns.Contains("MobileNo") ? Convert.ToString(row["MobileNo"]) : "";
            model.Caption = row.Table.Columns.Contains("Caption") ? Convert.ToString(row["Caption"]) : "";
            model.UploadedFileName = row.Table.Columns.Contains("UploadedFileName") ? Convert.ToString(row["UploadedFileName"]) : "";
            model.UniqueFileID = row.Table.Columns.Contains("UniqueFileID") ? Convert.ToInt64(row["UniqueFileID"]) : 0;
            model.UniqueFileName = row.Table.Columns.Contains("UniqueFileName") ? Convert.ToString(row["UniqueFileName"]) : "";
            model.FolderID = row.Table.Columns.Contains("FolderID") ? Convert.ToString(row["FolderID"]) : "";
            model.Status = row.Table.Columns.Contains("Status") ? Convert.ToInt32(row["Status"]) : 0;
            model.SetDate = row.Table.Columns.Contains("SetDate") ? Convert.ToString(row["SetDate"]) : "";
            model.Tag1 = row.Table.Columns.Contains("Tag1") ? Convert.ToString(row["Tag1"]) : "";
            model.Tag2 = row.Table.Columns.Contains("Tag2") ? Convert.ToString(row["Tag2"]) : "";
            model.Tag3 = row.Table.Columns.Contains("Tag3") ? Convert.ToString(row["Tag3"]) : "";
            model.Tag4 = row.Table.Columns.Contains("Tag4") ? Convert.ToString(row["Tag4"]) : "";
            model.Tag5 = row.Table.Columns.Contains("Tag5") ? Convert.ToString(row["Tag5"]) : "";

            return model;

        }
    }
}
