using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace PMS.Core.Models.Prescription
{
	public class SmartRXMedicineDetails
	{
		public string CompanyID {get;set;}
		public string UserID  {get;set;}
		public string PrescriptionID   {get;set;}
		public string MedicinName {get;set;}
		public string Quantity   {get;set;}
		public string Frequency {get;set;}
		public string Dose { get; set; }
		public string Duration {get;set;}
		public string Notes {get;set;}
		public string UnitCost { get; set; }

		          

		public string Indication { get; set; }
		public string DoseDescription { get; set; }
		public string Administration { get; set; }
		public string Contradication { get; set; }
		public string SideEffects { get; set; }
		public string PrecautionsAndWarnings { get; set; }
		public string PregnancyAndLactation { get; set; }
		public string ModeOfAction { get; set; }
		public string Interaction { get; set; }

		public string DurationInDays { get; set; }
		public string TotalQuantity { get; set; }
		public string TotalCost { get; set; }
		public string DoseNumber { get; set; }
		public string ProductID { get; set; }
		public string Manufacturer { get; set; }

		public static SmartRXMedicineDetails ConvertToModel(DataRow row)
		{
			var model = new SmartRXMedicineDetails();
			model.CompanyID = row.Table.Columns.Contains("CompanyID") ? Convert.ToString(row["CompanyID"]) : "";
			model.UserID = row.Table.Columns.Contains("UserID") ? Convert.ToString(row["UserID"]) : "";
			model.PrescriptionID = row.Table.Columns.Contains("PrescriptionID") ? Convert.ToString(row["PrescriptionID"]) : "";
			model.ProductID = row.Table.Columns.Contains("ProductID") ? Convert.ToString(row["ProductID"]) : "";
			model.MedicinName = row.Table.Columns.Contains("MedicinName") ? Convert.ToString(row["MedicinName"]) : "";
			model.Quantity = row.Table.Columns.Contains("Quantity") ? Convert.ToString(row["Quantity"]) : "";
			model.Frequency = row.Table.Columns.Contains("Frequency") ? Convert.ToString(row["Frequency"]) : "";
			model.Dose = row.Table.Columns.Contains("Dose") ? Convert.ToString(row["Dose"]) : "";
			model.Duration = row.Table.Columns.Contains("Duration") ? Convert.ToString(row["Duration"]) : "";
			model.Notes = row.Table.Columns.Contains("Notes") ? Convert.ToString(row["Notes"]) : "";
			model.UnitCost = row.Table.Columns.Contains("UnitCost") ? Convert.ToString(row["UnitCost"]) : "";
			model.DurationInDays = row.Table.Columns.Contains("DurationInDays") ? Convert.ToString(row["DurationInDays"]) : "";
			model.TotalQuantity = row.Table.Columns.Contains("TotalQuantity") ? Convert.ToString(row["TotalQuantity"]) : "";
			model.TotalCost = row.Table.Columns.Contains("TotalCost") ? Convert.ToString(row["TotalCost"]) : "";
			model.DoseNumber = row.Table.Columns.Contains("DoseNumber") ? Convert.ToString(row["DoseNumber"]) : "";
			model.Manufacturer = row.Table.Columns.Contains("Manufacturer") ? Convert.ToString(row["Manufacturer"]) : "";

			return model;
		}
	}
}
