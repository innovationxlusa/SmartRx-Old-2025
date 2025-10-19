using PMS.Core.BLL.Prescription.Interfaces;
using PMS.Core.Data.Common.Interfaces;
using PMS.Core.Data.Common.Repositories;
using PMS.Core.Data.Prescription.Interfaces;
using PMS.Core.Data.Prescription.Repositories;
using PMS.Core.Models.Common;
using PMS.Core.Models.Prescription;
using PMS.Core.Utility.Data;
using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace PMS.Core.BLL.Prescription.Manager
{
    public class SmartRxManager: BllCommon, ISmartRxManager
    {
        private readonly ISmartRxRepository _repository;
        private readonly ICommonRepository _commonRepository;

        public SmartRxManager()
        {
            _repository = new SmartRxRepository(_dbContext);
            _commonRepository = new CommonRepository(_dbContext);
        }

        public Message AddToFavourites(Favourites model)
        {
            var transactionOptions = new TransactionOptions
            {
                Timeout = new TimeSpan(0, 0, 9999)
            };

            using (var ts = new TransactionScope(TransactionScopeOption.RequiresNew, transactionOptions))
            {
                Message message;
                try
                {
                    _dbContext.Open();
                    _repository.AddToFavourites(model);
                    message = SetMessages.SetSuccessMessage("Added to favourites.");

                    ts.Complete();

                }
                catch (Exception ex)
                {
                    message = SetMessages.SetErrorMessage(ex.Message);
                }
                finally
                {
                    _commonRepository.CreateAwardLog(null, model.PrescriptionID, UserReward.AddToFavorites, null);
                    _dbContext.Close();
                }
                return message;
            }
        }

        public Message CreateBugReport(Report model)
        {
            var transactionOptions = new TransactionOptions
            {
                Timeout = new TimeSpan(0, 0, 9999)
            };

            using (var ts = new TransactionScope(TransactionScopeOption.RequiresNew, transactionOptions))
            {
                Message message;
                try
                {
                    _dbContext.Open();
                    _repository.CreateBugReport(model);
                    message = SetMessages.SetSuccessMessage("Report Submitted.");

                    ts.Complete();

                }
                catch (Exception ex)
                {
                    message = SetMessages.SetErrorMessage(ex.Message);
                }
                finally
                {
                    _dbContext.Close();
                }
                return message;
            }
        }

        public Message UpdateUserInput(UserInput model)
        {
            var transactionOptions = new TransactionOptions
            {
                Timeout = new TimeSpan(0, 0, 9999)
            };

            using (var ts = new TransactionScope(TransactionScopeOption.RequiresNew, transactionOptions))
            {
                Message message;
                try
                {
                    _dbContext.Open();
                    _repository.UpdateUserInput(model);
                    message = SetMessages.SetSuccessMessage("Added to favourites.");

                    ts.Complete();

                }
                catch (Exception ex)
                {
                    message = SetMessages.SetErrorMessage(ex.Message);
                }
                finally
                {
                    _commonRepository.CreateAwardLog(null, model.PrescriptionID, UserReward.AddToFavorites, null);
                    _dbContext.Close();
                }
                return message;
            }
        }

        public Message AddVitals(Vitals model)
        {
            var transactionOptions = new TransactionOptions
            {
                Timeout = new TimeSpan(0, 0, 9999)
            };

            using (var ts = new TransactionScope(TransactionScopeOption.RequiresNew, transactionOptions))
            {
                Message message;
                try
                {
                    _dbContext.Open();
                    _repository.AddVitals(model);
                    message = SetMessages.SetSuccessMessage("Added to favourites.");

                    ts.Complete();

                }
                catch (Exception ex)
                {
                    message = SetMessages.SetErrorMessage(ex.Message);
                }
                finally
                {
                    _commonRepository.CreateAwardLog(null, model.PrescriptionID, UserReward.AddedVitals, null);
                    _dbContext.Close();
                }
                return message;
            }
        }

        public Message DeleteVital(string prescriptionId, string vitalId)
        {
            var transactionOptions = new TransactionOptions
            {
                Timeout = new TimeSpan(0, 0, 9999)
            };

            using (var ts = new TransactionScope(TransactionScopeOption.RequiresNew, transactionOptions))
            {
                Message message;
                try
                {
                    _dbContext.Open();
                    _repository.DeleteVital(prescriptionId, vitalId);
                    message = SetMessages.SetSuccessMessage("Vital deleted.");

                    ts.Complete();

                }
                catch (Exception ex)
                {
                    message = SetMessages.SetErrorMessage(ex.Message);
                }
                finally
                {
                    _commonRepository.CreateAwardLog(null, prescriptionId, UserReward.DeletedVitals, null);
                    _dbContext.Close();
                }
                return message;
            }
        }

        public SmartRXMaster GetSmartRXMaster(string prescriptionId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetSmartRXMaster(prescriptionId);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public IEnumerable<SmartRXMedicineDetails> GetSmartRXMedicineDetailsWithPrice(string prescriptionId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetSmartRXMedicineDetailsWithPrice(prescriptionId);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public IEnumerable<SmartRXInvestigationDetails> GetSmartRXInvestigationDetailsWithPrice(string prescriptionId, string centerId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetSmartRXInvestigationDetailsWithPrice(prescriptionId, centerId);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public IEnumerable<Vitals> GetSmartRXVitals(string prescriptionId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetSmartRXVitals(prescriptionId);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public MedicineInfo GetSpecificMedicineDetails(string medicineId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetSpecificMedicineDetails(medicineId);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public IEnumerable<MedicineInfo> GetMedicineDetailsByGeneric(string medicineId, string genericId, int quantity, string orderBy)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetMedicineDetailsByGeneric(medicineId, genericId, quantity, orderBy);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public IEnumerable<Doctor> GetMyDoctors(string prescriptionId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetMyDoctors(prescriptionId);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _commonRepository.CreateAwardLog(null, prescriptionId, UserReward.ViewMyDoctors, null);
                _dbContext.Close();
            }
        }

        public string GetMedicineQuantity(string prescriptionId, string medicineId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetMedicineQuantity(prescriptionId, medicineId);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public IEnumerable<Visits> GetMyVisitsByDoctors(string prescriptionId, string doctorName)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetMyVisitsByDoctors(prescriptionId, doctorName);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _commonRepository.CreateAwardLog(null, prescriptionId, UserReward.ViewMyDoctors, null);
                _dbContext.Close();
            }
        }

        public IEnumerable<Visits> GetMyVisits(string prescriptionId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetMyVisits(prescriptionId);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _commonRepository.CreateAwardLog(null, prescriptionId, UserReward.ViewMyDoctors, null);
                _dbContext.Close();
            }
        }

        public MedicineInfo GetMedicineInfo(string productId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetMedicineInfo(productId);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public IEnumerable<DiagonosticTestCenter> GetAllTestCenter()
        {
            try
            {
                _dbContext.Open();
                return _repository.GetAllTestCenter();
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public IEnumerable<DiagonosticTestCenter> GetTestCenterByKeyword(string keyword)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetTestCenterByKeyword(keyword);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public RxSummary GetRxSummary(string prescriptionId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetRxSummary(prescriptionId);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public IEnumerable<MedicineInfo> GetMedicineFAQ(string productId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetMedicineFAQ(productId);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public IEnumerable<MedicineInfo> GetLabFAQ(string testId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetLabFAQ(testId);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public IEnumerable<LabComparison> GetLabComparisonOverall(string centerId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetLabComparisonOverall(centerId);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }
        
        public IEnumerable<LabComparison> GetLabComparisonTest(string prescriptionId, string centerId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetLabComparisonTest(prescriptionId, centerId);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _commonRepository.CreateAwardLog(null, prescriptionId, UserReward.ViewLabComparison, null);
                _dbContext.Close();
            }
        }

        public IEnumerable<LabComparison> GetAllLabComparisonTest(string prescriptionId, string centerId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetAllLabComparisonTest(prescriptionId, centerId);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _commonRepository.CreateAwardLog(null, prescriptionId, UserReward.ViewLabComparison, null);
                _dbContext.Close();
            }
        }

        public IEnumerable<MedicineInfo> GetMyFavouriteMedicines(string prescriptionId, string category)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetMyFavouriteMedicines(prescriptionId, category);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public IEnumerable<DiagonosticTestCenter> GetMyFavouriteLabs(string prescriptionId, string category)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetMyFavouriteLabs(prescriptionId, category);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public IEnumerable<Vitals> GetAllVitals()
        {
            try
            {
                _dbContext.Open();
                return _repository.GetAllVitals();
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public Vitals GetVitalDetails(string vitalId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetVitalDetails(vitalId);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public SmartRxChart GetSmartRxChart(string prescriptionId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetSmartRxChart(prescriptionId);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public SmartRxConfiguration GetSmartRxConfiguration(string prescriptionId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetSmartRxConfiguration(prescriptionId);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public DiagonosticTestCenter GetCenterDetails(string centerId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetCenterDetails(centerId);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }
    }
}
