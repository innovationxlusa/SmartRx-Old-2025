using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;

namespace PMS.Core.Models.Prescription
{
  public class UserWiseFile
    {
        public string Caption { get; set; }
        public string UploadedFileName { get; set; }
        public string UniqueFileID { get; set; }
        public string UniqueFileName { get; set; }
        public string FileUploadDate { get; set; }
        public string FilePath { get; set; }
        public string ThumbnailPath { get; set; }
        public bool IsSmartRxExists { get; set; }

        public static UserWiseFile ConvertToModel(DataRow row, string filePath)
        {
            var model = new UserWiseFile();

            model.Caption = row.Table.Columns.Contains("Caption") ? Convert.ToString(row["Caption"]) : "";
            model.UploadedFileName = row.Table.Columns.Contains("UploadedFileName") ? Convert.ToString(row["UploadedFileName"]) : "";
            model.UniqueFileID = row.Table.Columns.Contains("UniqueFileID") ? Convert.ToString(row["UniqueFileID"]) : "";
            model.UniqueFileName = row.Table.Columns.Contains("UniqueFileName") ? Convert.ToString(row["UniqueFileName"]) : "";
            model.FileUploadDate = row.Table.Columns.Contains("FileUploadDate") ? Convert.ToString(row["FileUploadDate"]) : "";
            model.IsSmartRxExists = row.Table.Columns.Contains("IsSmartRxExists") ? Convert.ToBoolean(row["IsSmartRxExists"]) : false;
            model.FilePath = GetImageInDataUrl(filePath + (row.Table.Columns.Contains("UniqueFileName") ? Convert.ToString(row["UniqueFileName"]) : ""));
            model.ThumbnailPath = GetImageInDataUrl(filePath + "/Thumbnail/" + (row.Table.Columns.Contains("UniqueFileName") ? Convert.ToString(row["UniqueFileName"]) : ""));

            return model;

        }
        public static string GetImageInDataUrl(string url)
        {
            if (!string.IsNullOrEmpty(url))
            {
                byte[] ret = System.IO.File.ReadAllBytes(url);
                StringBuilder sb = new StringBuilder();
                sb.Append("data:image/png;base64,");
                sb.Append(Convert.ToBase64String(ret, 0, ret.Length));
                return sb.ToString();
            }
            return null;
        }
    }
}
