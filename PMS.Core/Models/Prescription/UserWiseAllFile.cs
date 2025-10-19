using System;
using System.Data;
using System.Text;

namespace PMS.Core.Models.Prescription
{
    public  class UserWiseAllFile
    {        
        public string Caption { get; set; }
        public string UploadedFileName { get; set; }
        public string UniqueFileName { get; set; }
        public string UniqueFileID { get; set; }
        public string FileUploadDate { get; set; }
        public string FilePath { get; set; }
        public string ThumbnailPath { get; set; }
        public string Tag1 { get; set; }
        public string Tag2 { get; set; }
        public string Tag3 { get; set; }
        public string Tag4 { get; set; }
        public string Tag5 { get; set; }
        public string FolderID { get; set; }
        public bool IsSmartRxExists { get; set; }

        public static UserWiseAllFile ConvertToModel(DataRow row, string filePath)
        {
            var model = new UserWiseAllFile();

            model.Caption = row.Table.Columns.Contains("Caption") ? Convert.ToString(row["Caption"]) : "";
            model.UploadedFileName = row.Table.Columns.Contains("UploadedFileName") ? Convert.ToString(row["UploadedFileName"]) : "";
            model.UniqueFileName = row.Table.Columns.Contains("UniqueFileName") ? Convert.ToString(row["UniqueFileName"]) : "";
            model.UniqueFileID = row.Table.Columns.Contains("UniqueFileID") ? Convert.ToString(row["UniqueFileID"]) : "";
            model.FileUploadDate = row.Table.Columns.Contains("FileUploadDate") ? Convert.ToString(row["FileUploadDate"]) : "";
            model.FileUploadDate = row.Table.Columns.Contains("FileUploadDate") ? Convert.ToString(row["FileUploadDate"]) : "";
            model.Tag1 = row.Table.Columns.Contains("Tag1") ? Convert.ToString(row["Tag1"]) : "";
            model.Tag2 = row.Table.Columns.Contains("Tag2") ? Convert.ToString(row["Tag2"]) : "";
            model.Tag3 = row.Table.Columns.Contains("Tag3") ? Convert.ToString(row["Tag3"]) : "";
            model.Tag4 = row.Table.Columns.Contains("Tag4") ? Convert.ToString(row["Tag4"]) : "";
            model.Tag5 = row.Table.Columns.Contains("Tag5") ? Convert.ToString(row["Tag5"]) : "";
            model.FolderID = row.Table.Columns.Contains("FolderID") ? Convert.ToString(row["FolderID"]) : "";
            model.IsSmartRxExists = row.Table.Columns.Contains("IsSmartRxExists") ? Convert.ToBoolean(row["IsSmartRxExists"]) : false;
            model.FilePath= GetImageInDataUrl(filePath+ (row.Table.Columns.Contains("UniqueFileName") ? Convert.ToString(row["UniqueFileName"]) : ""));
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
