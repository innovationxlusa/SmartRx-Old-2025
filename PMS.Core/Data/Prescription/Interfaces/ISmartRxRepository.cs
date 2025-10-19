using PMS.Core.Models.Prescription;
using System;
using System.Collections.Generic;
using System.Text;

namespace PMS.Core.Data.Prescription.Interfaces
{
    public interface ISmartRxRepository
    {
        SmartRXMaster GetSmartRXMaster(string prescriptionId);
        IEnumerable<SmartRXMedicineDetails> GetSmartRXMedicineDetailsWithPrice(string prescriptionId);
        IEnumerable<SmartRXInvestigationDetails> GetSmartRXInvestigationDetailsWithPrice(string prescriptionId, string centerId);
        IEnumerable<Vitals> GetSmartRXVitals(string fileName);
        IEnumerable<Doctor> GetMyDoctors(string prescriptionId);
        IEnumerable<Visits> GetMyVisitsByDoctors(string prescriptionId, string doctorName);
        IEnumerable<Visits> GetMyVisits(string prescriptionId);
        MedicineInfo GetMedicineInfo(string productId);
        IEnumerable<DiagonosticTestCenter> GetAllTestCenter();
        MedicineInfo GetSpecificMedicineDetails(string medicineId);
        IEnumerable<MedicineInfo> GetMedicineDetailsByGeneric(string medicineId, string genericId, int quantity, string orderBy);
        RxSummary GetRxSummary(string prescriptionId);
        IEnumerable<MedicineInfo> GetMedicineFAQ(string medicineId);
        int AddToFavourites(Favourites model);
        IEnumerable<DiagonosticTestCenter> GetTestCenterByKeyword(string keyword);
        IEnumerable<LabComparison> GetLabComparisonOverall(string centerId);
        IEnumerable<LabComparison> GetLabComparisonTest(string prescriptionId, string centerId);
        IEnumerable<LabComparison> GetAllLabComparisonTest(string prescriptionId, string centerId);
        IEnumerable<MedicineInfo> GetMyFavouriteMedicines(string prescriptionId, string category);
        IEnumerable<Vitals> GetAllVitals();
        Vitals GetVitalDetails(string vitalId);
        int AddVitals(Vitals model);
        IEnumerable<MedicineInfo> GetLabFAQ(string testId);
        SmartRxChart GetSmartRxChart(string prescriptionId);
        IEnumerable<DiagonosticTestCenter> GetMyFavouriteLabs(string prescriptionId, string category);
        int UpdateUserInput(UserInput model);
        SmartRxConfiguration GetSmartRxConfiguration(string prescriptionId);
        int DeleteVital(string prescriptionId, string vitalId);
        string GetMedicineQuantity(string prescriptionId, string medicineId);
        DiagonosticTestCenter GetCenterDetails(string centerId);
        int CreateBugReport(Report model);
    }
}
