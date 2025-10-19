using System;
using System.Data;

namespace PMS.Core.Models.Prescription
{
	public class MedicineInfo
	{
		public string CompanyID { get; set; }
		public string ProductID { get; set; }
		public string ProductName { get; set; }
		public string UnitCost { get; set; }
		public string Indication { get; set; }
		public string Pharmacology { get; set; }
		public string DoseDescription { get; set; }
		public string Administration { get; set; }
		public string Contradication { get; set; }
		public string SideEffects { get; set; }
		public string PrecautionsAndWarnings { get; set; }
		public string PregnancyAndLactation { get; set; }
		public string ModeOfAction { get; set; }
		public string Interaction { get; set; }
		public string OverdoseEffects { get; set; }
		public string TherapeuticClass { get; set; }
		public string StorageConditions { get; set; }
		public string UnitQuantity { get; set; }
		public string Unit { get; set; }
		public string PackType { get; set; }
		public string PackSize { get; set; }
		public string DARNo { get; set; }
		public string Strength { get; set; }
		public string CategoryID { get; set; }
		public string Category { get; set; }
		public string GenericID { get; set; }
		public string Generic { get; set; }
		public string ManufacturerID { get; set; }
		public string Manufacturer { get; set; }
		public string Price { get; set; }
		public string CostDifference { get; set; }
		public string PriceDifference { get; set; }
		public bool IsCheaper { get; set; }
		public bool IsCostlier { get; set; }
		public bool IsSame { get; set; }
		public bool IsFavourite { get; set; }
		public bool IsNotFavourite { get; set; }
		public string FAQQuestion { get; set; }
		public string FAQAnswer { get; set; }
		public string Ordering { get; set; }

		public static MedicineInfo ConvertToModel(DataRow row)
		{
			var model = new MedicineInfo();
			model.CompanyID = row.Table.Columns.Contains("CompanyID") ? Convert.ToString(row["CompanyID"]) : "";
			model.ProductID = row.Table.Columns.Contains("ProductID") ? Convert.ToString(row["ProductID"]) : "";
			model.ProductName = row.Table.Columns.Contains("ProductName") ? Convert.ToString(row["ProductName"]) : "";
			model.UnitCost = row.Table.Columns.Contains("UnitCost") ? Convert.ToString(row["UnitCost"]) : "";
			model.Indication = row.Table.Columns.Contains("Indication") ? Convert.ToString(row["Indication"]) : "";
			model.DoseDescription = row.Table.Columns.Contains("DoseDescription") ? Convert.ToString(row["DoseDescription"]) : "";
			model.Administration = row.Table.Columns.Contains("Administration") ? Convert.ToString(row["Administration"]) : "";
			model.Pharmacology = row.Table.Columns.Contains("Pharmacology") ? Convert.ToString(row["Pharmacology"]) : "";
			model.Contradication = row.Table.Columns.Contains("Contradication") ? Convert.ToString(row["Contradication"]) : "";
			model.SideEffects = row.Table.Columns.Contains("SideEffects") ? Convert.ToString(row["SideEffects"]) : "";
			model.PrecautionsAndWarnings = row.Table.Columns.Contains("PrecautionsAndWarnings") ? Convert.ToString(row["PrecautionsAndWarnings"]) : "";
			model.PregnancyAndLactation = row.Table.Columns.Contains("PregnancyAndLactation") ? Convert.ToString(row["PregnancyAndLactation"]) : "";
			model.ModeOfAction = row.Table.Columns.Contains("ModeOfAction") ? Convert.ToString(row["ModeOfAction"]) : "";
			model.Interaction = row.Table.Columns.Contains("Interaction") ? Convert.ToString(row["Interaction"]) : "";
			model.Unit = row.Table.Columns.Contains("Unit") ? Convert.ToString(row["Unit"]) : "";
			model.UnitQuantity = row.Table.Columns.Contains("UnitQuantity") ? Convert.ToString(row["UnitQuantity"]) : "";
			model.PackType = row.Table.Columns.Contains("PackType") ? Convert.ToString(row["PackType"]) : "";
			model.PackSize = row.Table.Columns.Contains("PackSize") ? Convert.ToString(row["PackSize"]) : "";
			model.DARNo = row.Table.Columns.Contains("DARNo") ? Convert.ToString(row["DARNo"]) : "";
			model.OverdoseEffects = row.Table.Columns.Contains("OverdoseEffects") ? Convert.ToString(row["OverdoseEffects"]) : "";
			model.TherapeuticClass = row.Table.Columns.Contains("TherapeuticClass") ? Convert.ToString(row["TherapeuticClass"]) : "";
			model.StorageConditions = row.Table.Columns.Contains("StorageConditions") ? Convert.ToString(row["StorageConditions"]) : "";
			model.Strength = row.Table.Columns.Contains("Strength") ? Convert.ToString(row["Strength"]) : "";
			model.CategoryID = row.Table.Columns.Contains("CategoryID") ? Convert.ToString(row["CategoryID"]) : "";
			model.Category = row.Table.Columns.Contains("Category") ? Convert.ToString(row["Category"]) : "";
			model.GenericID = row.Table.Columns.Contains("GenericID") ? Convert.ToString(row["GenericID"]) : "";
			model.Generic = row.Table.Columns.Contains("Generic") ? Convert.ToString(row["Generic"]) : "";
			model.ManufacturerID = row.Table.Columns.Contains("ManufacturerID") ? Convert.ToString(row["ManufacturerID"]) : "";
			model.Manufacturer = row.Table.Columns.Contains("Manufacturer") ? Convert.ToString(row["Manufacturer"]) : "";
			model.Price = row.Table.Columns.Contains("Price") ? Convert.ToString(row["Price"]) : "";

			return model;
		}

		public static MedicineInfo ConvertToSummaryModel(DataRow row)
		{
			var model = new MedicineInfo();
			model.CompanyID = row.Table.Columns.Contains("CompanyID") ? Convert.ToString(row["CompanyID"]) : "";
			model.ProductID = row.Table.Columns.Contains("ProductID") ? Convert.ToString(row["ProductID"]) : "";
			model.ProductName = row.Table.Columns.Contains("ProductName") ? Convert.ToString(row["ProductName"]) : "";
			model.UnitCost = row.Table.Columns.Contains("UnitCost") ? Convert.ToString(row["UnitCost"]) : "";
			model.Strength = row.Table.Columns.Contains("Strength") ? Convert.ToString(row["Strength"]) : "";
			model.CategoryID = row.Table.Columns.Contains("CategoryID") ? Convert.ToString(row["CategoryID"]) : "";
			model.Category = row.Table.Columns.Contains("Category") ? Convert.ToString(row["Category"]) : "";
			model.GenericID = row.Table.Columns.Contains("GenericID") ? Convert.ToString(row["GenericID"]) : "";
			model.Generic = row.Table.Columns.Contains("Generic") ? Convert.ToString(row["Generic"]) : "";
			model.ManufacturerID = row.Table.Columns.Contains("ManufacturerID") ? Convert.ToString(row["ManufacturerID"]) : "";
			model.Manufacturer = row.Table.Columns.Contains("Manufacturer") ? Convert.ToString(row["Manufacturer"]) : "";
			model.Price = row.Table.Columns.Contains("Price") ? Convert.ToString(row["Price"]) : "";
			model.IsCheaper = row.Table.Columns.Contains("IsCheaper") ? Convert.ToBoolean(row["IsCheaper"]) : false;
			model.IsCostlier = row.Table.Columns.Contains("IsCostlier") ? Convert.ToBoolean(row["IsCostlier"]) : false;
			model.IsSame = row.Table.Columns.Contains("IsSame") ? Convert.ToBoolean(row["IsSame"]) : false;
			model.CostDifference = row.Table.Columns.Contains("CostDifference") ? Convert.ToString(row["CostDifference"]) : "";
			model.PriceDifference = row.Table.Columns.Contains("PriceDifference") ? Convert.ToString(row["PriceDifference"]) : "";
			model.IsFavourite = row.Table.Columns.Contains("IsFavourite") ? Convert.ToBoolean(row["IsFavourite"]) : false;
			model.IsNotFavourite = row.Table.Columns.Contains("IsNotFavourite") ? Convert.ToBoolean(row["IsNotFavourite"]) : false;

			return model;
		}

		public static MedicineInfo ConvertToFAQ(DataRow row)
		{
			var model = new MedicineInfo();
			model.CompanyID = row.Table.Columns.Contains("CompanyID") ? Convert.ToString(row["CompanyID"]) : "";
			model.FAQQuestion = row.Table.Columns.Contains("Question") ? Convert.ToString(row["Question"]) : "";
			model.FAQAnswer = row.Table.Columns.Contains("Answer") ? Convert.ToString(row["Answer"]) : "";
			model.Ordering = row.Table.Columns.Contains("Order") ? Convert.ToString(row["Order"]) : "";
			return model;
		}
	}
}
