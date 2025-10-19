using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace PMS.Core.Models.Prescription
{
	public class SmartRXInvestigationDetails
	{
		public string CompanyID {get;set;}
		public string UserID   {get;set;}
		public string PrescriptionID   {get;set;}
		public string InvestigationID { get; set; }
		public string Investigation {get;set;}
		public string Instruction {get;set;}
		public string Notes {get;set;}
		public string Price { get; set; }
		public string PriceRange { get; set; }
		public string PriceAvarage { get; set; }
		public string CenterName { get; set; }
		public string CenterAddress { get; set; }
		public string CenterPhoneNo { get; set; }
		public string CenterWebAddress { get; set; }
		public string GenericName { get; set; }
		public string GenericDescription { get; set; }
		public string Specimen { get; set; }
		public string Schedule { get; set; }
		public string ReportDeliveryTime { get; set; }

		public static SmartRXInvestigationDetails ConvertToModel(DataRow row)
		{
			var model = new SmartRXInvestigationDetails();
			model.CompanyID = row.Table.Columns.Contains("CompanyID") ? Convert.ToString(row["CompanyID"]) : "";
			model.UserID = row.Table.Columns.Contains("UserID") ? Convert.ToString(row["UserID"]) : "";
			model.PrescriptionID = row.Table.Columns.Contains("PrescriptionID") ? Convert.ToString(row["PrescriptionID"]) : "";
			model.InvestigationID = row.Table.Columns.Contains("InvestigationID") ? Convert.ToString(row["InvestigationID"]) : "";
			model.Investigation = row.Table.Columns.Contains("Investigation") ? Convert.ToString(row["Investigation"]) : "";
			model.Instruction = row.Table.Columns.Contains("Instruction") ? Convert.ToString(row["Instruction"]) : "";
			model.Notes = row.Table.Columns.Contains("Notes") ? Convert.ToString(row["Notes"]) : "";
			model.Price = row.Table.Columns.Contains("Price") ? Convert.ToString(row["Price"]) : "";
			model.PriceRange = row.Table.Columns.Contains("PriceRange") ? Convert.ToString(row["PriceRange"]) : "";
			model.PriceAvarage = row.Table.Columns.Contains("PriceAvarage") ? Convert.ToString(row["PriceAvarage"]) : "";
			model.CenterName = row.Table.Columns.Contains("CenterName") ? Convert.ToString(row["CenterName"]) : "";
			model.CenterAddress = row.Table.Columns.Contains("CenterAddress") ? Convert.ToString(row["CenterAddress"]) : "";
			model.CenterPhoneNo = row.Table.Columns.Contains("CenterPhoneNo") ? Convert.ToString(row["CenterPhoneNo"]) : "";
			model.CenterWebAddress = row.Table.Columns.Contains("CenterWebAddress") ? Convert.ToString(row["CenterWebAddress"]) : "";
			model.GenericName = row.Table.Columns.Contains("GenericName") ? Convert.ToString(row["GenericName"]) : "";
			model.GenericDescription = row.Table.Columns.Contains("GenericDescription") ? Convert.ToString(row["GenericDescription"]) : "";
			model.Specimen = row.Table.Columns.Contains("Specimen") ? Convert.ToString(row["Specimen"]) : "";
			model.Schedule = row.Table.Columns.Contains("Schedule") ? Convert.ToString(row["Schedule"]) : "";
			model.ReportDeliveryTime = row.Table.Columns.Contains("ReportDeliveryTime") ? Convert.ToString(row["ReportDeliveryTime"]) : "";

			return model;
		}
	}
}
