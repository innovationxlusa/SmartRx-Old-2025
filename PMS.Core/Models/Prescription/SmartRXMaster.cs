using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace PMS.Core.Models.Prescription
{
	public class SmartRXMaster
	{
		public string CompanyID { get; set; }
		public string UserID {get;set;}
		public string PrescriptionID  {get;set;}
		public string FilePath {get;set;}
		public string PrescriptionDate {get;set;}
		public string ChemberName {get;set;}
		public string ContactNo {get;set;}
		public string Address1 {get;set;}
		public string Address2 {get;set;}
		public string Area {get;set;}
		public string District {get;set;}
		public string PostalCode {get;set;}
		public string VisitingHours {get;set;}
		public string ChemberRemarks {get;set;}
		public string DoctorName {get;set;}
		public string DoctorSpecialization {get;set;}
		public string DoctorDepartment {get;set;}
		public string DoctorDesignation {get;set;}
		public string BMDCRegistrationNo {get;set;}
		public string DoctorRemarks {get;set;}
		public string PatientName {get;set;}
		public string Age {get;set;}
		public string Gender {get;set;}
		public string BloodGroup {get;set;}
		public string PatientAddress {get;set;}
		public string PatientContactNo {get;set;}
		public string PatientWeight {get;set;}
		public string PatientBloodPressure {get;set;}
		public string ChiefComplaint {get;set;}
		public string PresentIllness {get;set;}
		public string PastIllness {get;set;}
		public string MedicineHistory {get;set;}
		public string PastInvestigationRecord {get;set;}
		public string PatientHistoryRemarks {get;set;}
		public string GeneralExamination {get;set;}
		public string SystemicExamination {get;set;}
		public string Diagonosis {get;set;}
		public string DiagonosisRemarks {get;set;}
		public string Restrictions {get;set;}
		public string Advice {get;set;}
		public string NextAppointmentDate {get;set;}
		public string NextAppointmentTime {get;set;}
		public string ReferredConsultentName {get;set;}
		public string ReferredConsultentSpecialization {get;set;}
		public string ReferredConsultentChember{get;set;}
		public string ReferredConsultentNotes {get;set;}
		public string DiscountMedicine {get;set;}
		public string DiscountLab {get;set;}
		public string Remarks {get;set;}
		public string EntryDate {get;set;}
		public string IsApproved {get;set;}
		public string IsRejected {get;set;}
		public string ApproverUserID {get;set;}
		public string ApprovalDate {get;set;}
		public string ApproverRemarks {get;set;}
		public string SetDate {get;set;}
		public string EntryUserID  {get;set;}

		public static SmartRXMaster ConvertToModel(DataRow row)
		{
			var model = new SmartRXMaster();
			model.CompanyID = row.Table.Columns.Contains("CompanyID") ? Convert.ToString(row["CompanyID"]) : "";
			model.UserID = row.Table.Columns.Contains("UserID") ? Convert.ToString(row["UserID"]) : "";
			model.PrescriptionID = row.Table.Columns.Contains("PrescriptionID") ? Convert.ToString(row["PrescriptionID"]) : "";
			model.FilePath = row.Table.Columns.Contains("FilePath") ? Convert.ToString(row["FilePath"]) : "";
			model.PrescriptionDate = row.Table.Columns.Contains("PrescriptionDate") ? string.IsNullOrEmpty(Convert.ToString(row["PrescriptionDate"])) ? Convert.ToString(row["PrescriptionDate"]) : Convert.ToString(row["PrescriptionDate"]).Substring(0,11) : "";
			model.ChemberName = row.Table.Columns.Contains("ChemberName") ? Convert.ToString(row["ChemberName"]) : "";
			model.ContactNo = row.Table.Columns.Contains("ContactNo") ? Convert.ToString(row["ContactNo"]) : "";
			model.Address1 = row.Table.Columns.Contains("Address1") ? Convert.ToString(row["Address1"]) : "";
			model.Address2 = row.Table.Columns.Contains("Address2") ? Convert.ToString(row["Address2"]) : "";
			model.Area = row.Table.Columns.Contains("Area") ? Convert.ToString(row["Area"]) : "";
			model.District = row.Table.Columns.Contains("District") ? Convert.ToString(row["District"]) : "";
			model.PostalCode = row.Table.Columns.Contains("PostalCode") ? Convert.ToString(row["PostalCode"]) : "";
			model.VisitingHours = row.Table.Columns.Contains("VisitingHours") ? Convert.ToString(row["VisitingHours"]) : "";
			model.ChemberRemarks = row.Table.Columns.Contains("ChemberRemarks") ? Convert.ToString(row["ChemberRemarks"]) : "";
			model.DoctorName = row.Table.Columns.Contains("DoctorName") ? Convert.ToString(row["DoctorName"]) : "";
			model.DoctorSpecialization = row.Table.Columns.Contains("DoctorSpecialization") ? Convert.ToString(row["DoctorSpecialization"]) : "";
			model.DoctorDepartment = row.Table.Columns.Contains("DoctorDepartment") ? Convert.ToString(row["DoctorDepartment"]) : "";
			model.DoctorDesignation = row.Table.Columns.Contains("DoctorDesignation") ? Convert.ToString(row["DoctorDesignation"]) : "";
			model.BMDCRegistrationNo = row.Table.Columns.Contains("BMDCRegistrationNo") ? Convert.ToString(row["BMDCRegistrationNo"]) : "";
			model.DoctorRemarks = row.Table.Columns.Contains("DoctorRemarks") ? Convert.ToString(row["DoctorRemarks"]) : "";
			model.PatientName = row.Table.Columns.Contains("PatientName") ? Convert.ToString(row["PatientName"]) : "";
			model.Age = row.Table.Columns.Contains("Age") ? Convert.ToString(row["Age"]) : "";
			model.Gender = row.Table.Columns.Contains("Gender") ? Convert.ToString(row["Gender"]) : "";
			model.BloodGroup = row.Table.Columns.Contains("BloodGroup") ? Convert.ToString(row["BloodGroup"]) : "";
			model.PatientAddress = row.Table.Columns.Contains("PatientAddress") ? Convert.ToString(row["PatientAddress"]) : "";
			model.PatientContactNo = row.Table.Columns.Contains("PatientContactNo") ? Convert.ToString(row["PatientContactNo"]) : "";
			model.PatientWeight = row.Table.Columns.Contains("PatientWeight") ? Convert.ToString(row["PatientWeight"]) : "";
			model.PatientBloodPressure = row.Table.Columns.Contains("PatientBloodPressure") ? Convert.ToString(row["PatientBloodPressure"]) : "";
			model.ChiefComplaint = row.Table.Columns.Contains("ChiefComplaint") ? Convert.ToString(row["ChiefComplaint"]) : "";
			model.PresentIllness = row.Table.Columns.Contains("PresentIllness") ? Convert.ToString(row["PresentIllness"]) : "";
			model.PastIllness = row.Table.Columns.Contains("PastIllness") ? Convert.ToString(row["PastIllness"]) : "";
			model.MedicineHistory = row.Table.Columns.Contains("MedicineHistory") ? Convert.ToString(row["MedicineHistory"]) : "";
			model.PastInvestigationRecord = row.Table.Columns.Contains("PastInvestigationRecord") ? Convert.ToString(row["PastInvestigationRecord"]) : "";
			model.PatientHistoryRemarks = row.Table.Columns.Contains("PatientHistoryRemarks") ? Convert.ToString(row["PatientHistoryRemarks"]) : "";
			model.GeneralExamination = row.Table.Columns.Contains("GeneralExamination") ? Convert.ToString(row["GeneralExamination"]) : "";
			model.SystemicExamination = row.Table.Columns.Contains("SystemicExamination") ? Convert.ToString(row["SystemicExamination"]) : "";
			model.Diagonosis = row.Table.Columns.Contains("Diagonosis") ? Convert.ToString(row["Diagonosis"]) : "";
			model.DiagonosisRemarks = row.Table.Columns.Contains("DiagonosisRemarks") ? Convert.ToString(row["DiagonosisRemarks"]) : "";
			model.Restrictions = row.Table.Columns.Contains("Restrictions") ? Convert.ToString(row["Restrictions"]) : "";
			model.Advice = row.Table.Columns.Contains("Advice") ? Convert.ToString(row["Advice"]) : "";
			model.NextAppointmentDate = row.Table.Columns.Contains("NextAppointmentDate") ? Convert.ToString(row["NextAppointmentDate"]) : "";
			model.NextAppointmentTime = row.Table.Columns.Contains("NextAppointmentTime") ? Convert.ToString(row["NextAppointmentTime"]) : "";
			model.ReferredConsultentName = row.Table.Columns.Contains("ReferredConsultentName") ? Convert.ToString(row["ReferredConsultentName"]) : "";
			model.ReferredConsultentSpecialization = row.Table.Columns.Contains("ReferredConsultentSpecialization") ? Convert.ToString(row["ReferredConsultentSpecialization"]) : "";
			model.ReferredConsultentChember = row.Table.Columns.Contains("ReferredConsultentChember") ? Convert.ToString(row["ReferredConsultentChember"]) : "";
			model.ReferredConsultentNotes = row.Table.Columns.Contains("ReferredConsultentNotes") ? Convert.ToString(row["ReferredConsultentNotes"]) : "";
			model.DiscountMedicine = row.Table.Columns.Contains("DiscountMedicine") ? Convert.ToString(row["DiscountMedicine"]) : "";
			model.DiscountLab = row.Table.Columns.Contains("DiscountLab") ? Convert.ToString(row["DiscountLab"]) : "";
			model.Remarks = row.Table.Columns.Contains("Remarks") ? Convert.ToString(row["Remarks"]) : "";
			model.EntryDate = row.Table.Columns.Contains("EntryDate") ? Convert.ToString(row["EntryDate"]) : "";
			model.IsApproved = row.Table.Columns.Contains("IsApproved") ? Convert.ToString(row["IsApproved"]) : "";
			model.IsRejected = row.Table.Columns.Contains("IsRejected") ? Convert.ToString(row["IsRejected"]) : "";
			model.ApproverUserID = row.Table.Columns.Contains("ApproverUserID") ? Convert.ToString(row["ApproverUserID"]) : "";
			model.ApprovalDate = row.Table.Columns.Contains("ApprovalDate") ? Convert.ToString(row["ApprovalDate"]) : "";
			model.ApproverRemarks = row.Table.Columns.Contains("ApproverRemarks") ? Convert.ToString(row["ApproverRemarks"]) : "";
			model.SetDate = row.Table.Columns.Contains("SetDate") ? Convert.ToString(row["SetDate"]) : "";
			model.EntryUserID = row.Table.Columns.Contains("EntryUserID") ? Convert.ToString(row["EntryUserID"]) : "";

			return model;
		}
	}
}
