using PMS.Core.Data.Prescription.Interfaces;
using PMS.Core.Models.Prescription;
using PMS.Core.Utility.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Linq;

namespace PMS.Core.Data.Prescription.Repositories
{
    public class SmartRxRepository: DataCommon, ISmartRxRepository
    {
        public SmartRxRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public SmartRXMaster GetSmartRXMaster(string fileName)
        {
            //_query = "Declare @PrescriptionID int,@UserID int select @PrescriptionID=UniqueFileID,@UserID=UserID From Prescription.RegisteredPrescriptionInfo Where UniqueFileName=@UniqueFileName Select * from Prescription.SmartRXMaster Where UserID=@UserID AND PrescriptionID=@PrescriptionID";
            _query = "Select * from Prescription.SmartRXMaster Where PrescriptionID=@UniqueFileName";
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UniqueFileName", Type = DbType.String, Value = fileName });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return SmartRXMaster.ConvertToModel(dt.Rows[0]);
            return null;
        }

        public IEnumerable<SmartRXMedicineDetails> GetSmartRXMedicineDetailsWithPrice(string fileName)
        {
            //_query = "Declare @PrescriptionID int,@UserID int select @PrescriptionID=UniqueFileID,@UserID=UserID From Prescription.RegisteredPrescriptionInfo Where UniqueFileName=@UniqueFileName Select * from Prescription.SmartRXMedicineDetails Where UserID=@UserID AND PrescriptionID=@PrescriptionID";
            _query = "Select p.*,ISNULL(m.Price,0) UnitCost,ISNULL(p.DurationInDays,0)*ISNULL(p.DoseNumber,0) TotalQuantity,p.DurationInDays*p.DoseNumber*ISNULL(m.Price,0) TotalCost,ma.ManufacturarName Manufacturer from Prescription.SmartRXMedicineDetails p Left Join [Prescription].[MedicineProductInfo] m on m.ProductID=p.ProductID Left Join [Prescription].[ManufacturerInfo] ma on ma.ManufacturerID=m.ManufacturerID Where p.PrescriptionID=@UniqueFileName";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UniqueFileName", Type = DbType.String, Value = fileName });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select SmartRXMedicineDetails.ConvertToModel(row);
            return null;
        }

        public MedicineInfo GetSpecificMedicineDetails(string medicineId)
        {
            _query = "Select m.CompanyID,m.ProductID,m.ProductName,m.Strength,m.CategoryID,m.GenericID,m.ManufacturerID,m.Price,g.GenericName Generic,c.CategoryName Category,ma.ManufacturarName Manufacturer From [Prescription].[MedicineProductInfo] m Left Join [Prescription].[MedicineGeneric] g on g.GenericID=m.GenericID Left Join [Prescription].[MedicineCategory] c on c.CategoryID=m.CategoryID Left Join [Prescription].[ManufacturerInfo] ma on ma.ManufacturerID=m.ManufacturerID where m.ProductID=@ProductID";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@ProductID", Type = DbType.String, Value = medicineId });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return MedicineInfo.ConvertToSummaryModel(dt.Rows[0]);
            return null;
        }

        public IEnumerable<MedicineInfo> GetMedicineFAQ(string medicineId)
        {
            _query = "Select f.* From [Prescription].[MedicineFAQ] f Inner Join [Prescription].[MedicineProductInfo] i on i.GenericID=f.ProductID where i.ProductID=@ProductID AND f.IsActive=1 Order By f.[Order] ASC";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@ProductID", Type = DbType.String, Value = medicineId });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select MedicineInfo.ConvertToFAQ(row);
            return null;
        }

        public IEnumerable<MedicineInfo> GetLabFAQ(string testId)
        {
            _query = "Select * From [Prescription].[LabFAQ] where TestID=@TestID AND IsActive=1 Order By [Order] ASC";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@TestID", Type = DbType.String, Value = testId });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select MedicineInfo.ConvertToFAQ(row);
            return null;
        }

        public IEnumerable<MedicineInfo> GetMedicineDetailsByGeneric(string medicineId, string genericId, int quantity, string orderBy)
        {
            _query = "EXEC [Prescription].[SP_GetMedicinesByGeneric] @MedicineID,@GenericID,@Quantity,@OrderBy";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@MedicineID", Type = DbType.String, Value = medicineId });
            _inputParameters.Add(new Parameter { Name = "@GenericID", Type = DbType.String, Value = genericId });
            _inputParameters.Add(new Parameter { Name = "@Quantity", Type = DbType.String, Value = quantity });
            _inputParameters.Add(new Parameter { Name = "@OrderBy", Type = DbType.String, Value = string.IsNullOrEmpty(orderBy) ? "%" : orderBy });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select MedicineInfo.ConvertToSummaryModel(row);
            return null;
        }

        public IEnumerable<SmartRXInvestigationDetails> GetSmartRXInvestigationDetailsWithPrice(string prescriptionId, string centerId)
        {
            //_query = "Declare @PrescriptionID int,@UserID int select @PrescriptionID=UniqueFileID,@UserID=UserID From Prescription.RegisteredPrescriptionInfo Where UniqueFileName=@UniqueFileName Select * from Prescription.SmartRXInvestigationDetails Where UserID=@UserID AND PrescriptionID=@PrescriptionID";
            _query = "EXEC [Prescription].[SP_GetLabInvestigationDetails] @PrescriptionID,@CenterID";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = prescriptionId });
            _inputParameters.Add(new Parameter { Name = "@CenterID", Type = DbType.String, Value = string.IsNullOrEmpty(centerId) ? "%" : centerId });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select SmartRXInvestigationDetails.ConvertToModel(row);
            return null;
        }

        public IEnumerable<Vitals> GetSmartRXVitals(string fileName)
        {
            _query = "Select v.CompanyID,v.UserID,v.PrescriptionID,vi.VitalID,v.VitalName,v.Reading,ISNULL(vi.MinValue,'N/A')MinValue,ISNULL(vi.MaxValue,'N/A')MaxValue,v.MeasurementUnit,v.Notes,Case When vi.MinValue IS NULL AND vi.MaxValue IS NULL Then 'N/A' Else Case When vi.MinValue IS NOT NULL AND vi.MaxValue IS NOT NULL Then vi.MinValue + ' - ' + vi.MaxValue Else ISNULL(vi.MinValue,'') + ISNULL(vi.MaxValue,'') END END Range From [Prescription].[SmartRXVitalDetails] v Left Join [Prescription].[Vitals] vi on vi.VitalName=v.VitalName Where v.PrescriptionID = @UniqueFileName";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UniqueFileName", Type = DbType.String, Value = fileName });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select Vitals.ConvertToModel(row);
            return null;
        }

        public IEnumerable<Doctor> GetMyDoctors(string prescriptionId)
        {
            _query = "EXEC [Prescription].[SP_GetMyDoctors] @PrescriptionID";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = prescriptionId });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select Doctor.ConvertToModel(row);
            return null;
        }

        public IEnumerable<Visits> GetMyVisitsByDoctors(string prescriptionId, string doctorName)
        {
            _query = "EXEC [Prescription].[SP_GetMyVisitsByDoctor] @PrescriptionID,@DoctorName";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = prescriptionId });
            _inputParameters.Add(new Parameter { Name = "@DoctorName", Type = DbType.String, Value = doctorName });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select Visits.ConvertToModel(row);
            return null;
        }

        public IEnumerable<Visits> GetMyVisits(string prescriptionId)
        {
            _query = "EXEC [Prescription].[SP_GetMyVisits] @PrescriptionID";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = prescriptionId });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select Visits.ConvertToModel(row);
            return null;
        }

        public MedicineInfo GetMedicineInfo(string productId)
        {
            _query = "Select top 1 m.*,g.GenericName Generic,c.CategoryName Category,mm.ManufacturarName Manufacturer From [Prescription].[MedicineProductInfo] m Left Join [Prescription].[MedicineCategory] c on c.CategoryID=m.CategoryID Left Join [Prescription].[MedicineGeneric] g on g.GenericID=m.GenericID Left Join [Prescription].[ManufacturerInfo] mm on mm.ManufacturerID=m.ManufacturerID Where m.ProductID=@ProductID";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@ProductID", Type = DbType.String, Value = productId });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return MedicineInfo.ConvertToModel(dt.Rows[0]);
            return null;
        }

        public IEnumerable<DiagonosticTestCenter> GetAllTestCenter()
        {
            _query = "Select * From [Prescription].[DiagonosticTestCenter] Where IsActive=1 Order By CenterName ASC";

            _inputParameters.Clear();
            //_inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = prescriptionId });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select DiagonosticTestCenter.ConvertToModel(row);
            return null;
        }

        public IEnumerable<DiagonosticTestCenter> GetTestCenterByKeyword(string keyword)
        {
            _query = "SELECT * FROM [Prescription].[DiagonosticTestCenter] WHERE CHARINDEX(ISNULL(@Keyword,Remarks), Remarks) > 0 AND IsActive=1 Order By CenterName ASC";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@Keyword", Type = DbType.String, Value = string.IsNullOrEmpty(keyword) ? (object)DBNull.Value : keyword });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select DiagonosticTestCenter.ConvertToModel(row);
            return null;
        }

        public RxSummary GetRxSummary(string prescriptionId)
        {
            _query = "EXEC [Prescription].[SP_GetRxSummary] @PrescriptionID";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = prescriptionId });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return RxSummary.ConvertToModel(dt.Rows[0]);
            return null;
        }

        public int AddToFavourites(Favourites model)
        {
            var query = new StringBuilder();
            query.Append("EXEC [Prescription].[SP_AddToFavourites] @PrescriptionID,@ProductID,@DoctorID,@CenterID,@TestID,@Remarks");
            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = string.IsNullOrEmpty(model.PrescriptionID) ? (object)DBNull.Value : model.PrescriptionID });
            _inputParameters.Add(new Parameter { Name = "@ProductID", Type = DbType.String, Value = string.IsNullOrEmpty(model.ProductID) ? (object)DBNull.Value : model.ProductID });
            _inputParameters.Add(new Parameter { Name = "@DoctorID", Type = DbType.String, Value = string.IsNullOrEmpty(model.DoctorID) ? (object)DBNull.Value : model.DoctorID });
            _inputParameters.Add(new Parameter { Name = "@CenterID", Type = DbType.String, Value = string.IsNullOrEmpty(model.CenterID) ? (object)DBNull.Value : model.CenterID });
            _inputParameters.Add(new Parameter { Name = "@TestID", Type = DbType.String, Value = string.IsNullOrEmpty(model.TestID) ? (object)DBNull.Value : model.TestID });
            _inputParameters.Add(new Parameter { Name = "@Remarks", Type = DbType.String, Value = string.IsNullOrEmpty(model.Remarks) ? (object)DBNull.Value : model.Remarks });

            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public IEnumerable<LabComparison> GetLabComparisonOverall(string centerId)
        {
            _query = "SELECT * FROM [Prescription].[DiagonosticTestCenter] WHERE CenterID IN (SELECT Items FROM [dbo].[SplitString](@CenterID, ',')) Order By CenterName ASC";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CenterID", Type = DbType.String, Value = string.IsNullOrEmpty(centerId) ? (object)DBNull.Value : centerId });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select LabComparison.ConvertToModel(row);
            return null;
        }

        public IEnumerable<LabComparison> GetLabComparisonTest(string prescriptionId, string centerId)
        {
            _query = "EXEC [Prescription].[SP_GetTestComparisonInfo] @PrescriptionID,@CenterID";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = string.IsNullOrEmpty(prescriptionId) ? (object)DBNull.Value : prescriptionId });
            _inputParameters.Add(new Parameter { Name = "@CenterID", Type = DbType.String, Value = string.IsNullOrEmpty(centerId) ? (object)DBNull.Value : centerId });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select LabComparison.ConvertToModel(row);
            return null;
        }

        public IEnumerable<LabComparison> GetAllLabComparisonTest(string prescriptionId, string centerId)
        {
            _query = "EXEC [Prescription].[SP_GetAllTestComparisonInfo] @PrescriptionID,@CenterID";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = string.IsNullOrEmpty(prescriptionId) ? (object)DBNull.Value : prescriptionId });
            _inputParameters.Add(new Parameter { Name = "@CenterID", Type = DbType.String, Value = string.IsNullOrEmpty(centerId) ? (object)DBNull.Value : centerId });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select LabComparison.ConvertToModel(row);
            return null;
        }

        public IEnumerable<MedicineInfo> GetMyFavouriteMedicines(string prescriptionId, string category)
        {
            _query = "EXEC [Prescription].[SP_GetMyFavourites] @PrescriptionID,@FavouriteCategory";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = string.IsNullOrEmpty(prescriptionId) ? (object)DBNull.Value : prescriptionId });
            _inputParameters.Add(new Parameter { Name = "@FavouriteCategory", Type = DbType.String, Value = string.IsNullOrEmpty(category) ? (object)DBNull.Value : category });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select MedicineInfo.ConvertToSummaryModel(row);
            return null;
        }

        public IEnumerable<DiagonosticTestCenter> GetMyFavouriteLabs(string prescriptionId, string category)
        {
            _query = "EXEC [Prescription].[SP_GetMyFavourites] @PrescriptionID,@FavouriteCategory";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = string.IsNullOrEmpty(prescriptionId) ? (object)DBNull.Value : prescriptionId });
            _inputParameters.Add(new Parameter { Name = "@FavouriteCategory", Type = DbType.String, Value = string.IsNullOrEmpty(category) ? (object)DBNull.Value : category });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select DiagonosticTestCenter.ConvertToModel(row);
            return null;
        }

        public IEnumerable<Vitals> GetAllVitals()
        {
            _query = "Select * From [Prescription].[Vitals]";

            _inputParameters.Clear();
            //_inputParameters.Add(new Parameter { Name = "@UniqueFileName", Type = DbType.String, Value = fileName });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select Vitals.ConvertToModel(row);
            return null;
        }

        public Vitals GetVitalDetails(string vitalId)
        {
            _query = "Select * From [Prescription].[Vitals] Where VitalID Like @VitalID";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@VitalID", Type = DbType.String, Value = string.IsNullOrEmpty(vitalId) ? "%" : vitalId });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return Vitals.ConvertToModel(dt.Rows[0]);
            return null;
        }

        public int AddVitals(Vitals model)
        {
            var query = new StringBuilder();
            query.Append("EXEC [Prescription].[SP_AddVitals] @PrescriptionID,@VitalID,@Reading");
            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = string.IsNullOrEmpty(model.PrescriptionID) ? (object)DBNull.Value : model.PrescriptionID });
            _inputParameters.Add(new Parameter { Name = "@VitalID", Type = DbType.String, Value = string.IsNullOrEmpty(model.VitalID) ? (object)DBNull.Value : model.VitalID });
            _inputParameters.Add(new Parameter { Name = "@Reading", Type = DbType.String, Value = string.IsNullOrEmpty(model.Reading) ? (object)DBNull.Value : model.Reading });

            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int CreateBugReport(Report model)
        {
            var query = new StringBuilder();
            query.Append("EXEC [Prescription].[SP_CreateBugReport] @PrescriptionID,@Screen,@ReportText");
            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = string.IsNullOrEmpty(model.PrescriptionID) ? (object)DBNull.Value : model.PrescriptionID });
            _inputParameters.Add(new Parameter { Name = "@Screen", Type = DbType.String, Value = model.Screen });
            _inputParameters.Add(new Parameter { Name = "@ReportText", Type = DbType.String, Value = model.ReportText });

            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public SmartRxChart GetSmartRxChart(string prescriptionId)
        {
            _query = "EXEC [Prescription].[SP_GetRxCostDistribution] @PrescriptionID";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = prescriptionId });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return SmartRxChart.ConvertToModel(dt.Rows[0]);
            return null;
        }

        public int UpdateUserInput(UserInput model)
        {
            var query = new StringBuilder();
            query.Append("EXEC [Prescription].[SP_UpdateUserInput] @PrescriptionID,@VisitFee,@TransportCost,@WaitingTime,@ConsultingTime,@Note");
            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = string.IsNullOrEmpty(model.PrescriptionID) ? (object)DBNull.Value : model.PrescriptionID });
            _inputParameters.Add(new Parameter { Name = "@VisitFee", Type = DbType.String, Value = string.IsNullOrEmpty(model.VisitFee) ? (object)DBNull.Value : model.VisitFee });
            _inputParameters.Add(new Parameter { Name = "@TransportCost", Type = DbType.String, Value = string.IsNullOrEmpty(model.TransportCost) ? (object)DBNull.Value : model.TransportCost });
            _inputParameters.Add(new Parameter { Name = "@WaitingTime", Type = DbType.String, Value = string.IsNullOrEmpty(model.WaitingTime) ? (object)DBNull.Value : model.WaitingTime });
            _inputParameters.Add(new Parameter { Name = "@ConsultingTime", Type = DbType.String, Value = string.IsNullOrEmpty(model.ConsultingTime) ? (object)DBNull.Value : model.ConsultingTime });
            _inputParameters.Add(new Parameter { Name = "@Note", Type = DbType.String, Value = string.IsNullOrEmpty(model.Note) ? (object)DBNull.Value : model.Note });

            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public SmartRxConfiguration GetSmartRxConfiguration(string prescriptionId)
        {
            _query = "EXEC [Prescription].[SP_GetSmartRxConfiguration] @PrescriptionID";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = prescriptionId });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return SmartRxConfiguration.ConvertToModel(dt.Rows[0]);
            return null;
        }

        public int DeleteVital(string prescriptionId, string vitalId)
        {
            var query = new StringBuilder();
            query.Append("EXEC [Prescription].[SP_DeleteVitals] @PrescriptionID,@VitalID");
            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = prescriptionId });
            _inputParameters.Add(new Parameter { Name = "@VitalID", Type = DbType.String, Value = vitalId });
            
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public string GetMedicineQuantity(string prescriptionId, string medicineId)
        {
            //_query = "Declare @PrescriptionID int,@UserID int select @PrescriptionID=UniqueFileID,@UserID=UserID From Prescription.RegisteredPrescriptionInfo Where UniqueFileName=@UniqueFileName Select * from Prescription.SmartRXMedicineDetails Where UserID=@UserID AND PrescriptionID=@PrescriptionID";
            _query = "Select ISNULL(p.DurationInDays,0)*ISNULL(p.DoseNumber,0) TotalQuantity from Prescription.SmartRXMedicineDetails p Left Join [Prescription].[MedicineProductInfo] m on m.ProductID=p.ProductID Left Join [Prescription].[ManufacturerInfo] ma on ma.ManufacturerID=m.ManufacturerID Where p.ProductID=@MedicineID AND p.PrescriptionID=@PrescriptionID";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = prescriptionId });
            _inputParameters.Add(new Parameter { Name = "@MedicineID", Type = DbType.String, Value = medicineId });

            return _dbContext.GetSingleString(_query, _inputParameters);
        }

        public DiagonosticTestCenter GetCenterDetails(string centerId)
        {
            _query = "Select CompanyID,CenterID,CenterName,Address,Area,MobileNo,PhoneNo,WebAddress From [Prescription].[DiagonosticTestCenter] Where CenterID=@CenterID";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CenterID", Type = DbType.String, Value = string.IsNullOrEmpty(centerId) ? "%" : centerId });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return DiagonosticTestCenter.ConvertToModel(dt.Rows[0]);
            return null;
        }

    }
}
