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
    public class RegisteredUserPrescriptionInfoManager : BllCommon, IRegisteredUserPrescriptionInfoManager
    {
        private readonly IRegisteredUserPrescriptionInfoRepository _repository;
        private readonly ICommonRepository _commonRepository;

        public RegisteredUserPrescriptionInfoManager()
        {
            _repository = new RegisteredUserPrescriptionInfoRepository(_dbContext);
            _commonRepository = new CommonRepository(_dbContext);
        }

        public IEnumerable<UserWiseFolder> GetUserFolderList(string userId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetUserFolderList(userId);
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

        public IEnumerable<UserWiseFolder> GetUserFolderListForSmartView(string userId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetUserFolderListForSmartView(userId);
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

        public Message AddUserFolder(UserWiseFolder model)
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
                    _repository.AddUserFolder(model);
                    message = SetMessages.SetSuccessMessage("New folder has been added.");
                    
                    ts.Complete();

                }
                catch (Exception ex)
                {
                    message = SetMessages.SetErrorMessage(ex.Message);
                }
                finally
                {
                    _commonRepository.CreateAwardLog(model.UserID, null, UserReward.AddFolder, null);
                    _dbContext.Close();
                }
                return message;
            }
        }

        public Message EditUserFolder(UserWiseFolder model)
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
                   
                    _repository.EditUserFolder(model);
                    message = SetMessages.SetSuccessMessage("Folder has been renamed.");
                    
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

        public Int64 GetNewUniqueFileID()
        {
            try
            {
                _dbContext.Open();
                return _repository.GetNewUniqueFileID();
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

        public void CreateFileSequence(Int64 uniqueFileId, string filePath)
        {
            var transactionOptions = new TransactionOptions
            {
                Timeout = new TimeSpan(0, 0, 9999)
            };

            using (var ts = new TransactionScope(TransactionScopeOption.RequiresNew, transactionOptions))
            {

                try
                {
                    _dbContext.Open();
                    _repository.CreateFileSequence(uniqueFileId, filePath);
                    ts.Complete();
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
                finally
                {
                    _dbContext.Close();
                }
            }
        }

        public Message Create(PrescriptionInfo prescription)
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

                    prescription.Status = 0;

                    _repository.Create(prescription);
                    _repository.CreateUserWiseFile(prescription);

                    message = SetMessages.SetSuccessMessage("Information saved Successfully.");

                    ts.Complete();

                }
                catch (Exception ex)
                {
                    message = SetMessages.SetErrorMessage(ex.Message);
                }
                finally
                {
                    _commonRepository.CreateAwardLog(prescription.UserID, null, UserReward.AddRX, null);
                    _dbContext.Close();
                }
                return message;
            }
        }

        public IEnumerable<UserWiseFile> GetUserFileList(UserWiseFolder model, string filePath)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetUserFileList(model,filePath);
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

        public IEnumerable<UserWiseFile> GetUserFileListForSmartView(UserWiseFolder model, string filePath)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetUserFileListForSmartView(model, filePath);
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

        public Message DeleteFile(string fileName)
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

                    int index = fileName.LastIndexOf('.');
                    var fileId = index == -1 ? fileName : fileName.Substring(0, index);

                    _repository.DeleteFile(fileId);                    

                    message = SetMessages.SetSuccessMessage("File has been successfully deleted.");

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

        public Message UpdateSmartRxRequest(string prescriptionId)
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

                    int affectedRow = 0;

                    affectedRow = _repository.UpdateSmartRxRequest(prescriptionId);

                    if(affectedRow > 0)
                    {
                        message = SetMessages.SetSuccessMessage("Process Completed.");
                    }
                    else
                    {
                        message = SetMessages.SetErrorMessage("Process Failed.");
                    }
                    

                    ts.Complete();

                }
                catch (Exception ex)
                {
                    message = SetMessages.SetErrorMessage(ex.Message);
                }
                finally
                {
                    _commonRepository.CreateAwardLog(null, prescriptionId, UserReward.RequestingForSmartRXDeduction, null);
                    _commonRepository.CreateAwardLog(null, prescriptionId, UserReward.RequestingForSmartRXAward, null);
                    _dbContext.Close();
                }
                return message;
            }
        }

        public Message DeleteFolder(Int64 folderId)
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
                    
                    _repository.DeleteFolder(folderId);

                    message = SetMessages.SetSuccessMessage("Folder has been successfully deleted.");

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

        public Message MoveFileAcrossFolder(PrescriptionInfo model)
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

                    int index = model.UniqueFileName.ToString().LastIndexOf('.');
                    var fileId = index == -1 ? model.UniqueFileName.ToString() : model.UniqueFileName.ToString().Substring(0, index);
                    
                    model.UniqueFileID =Convert.ToInt64(fileId);

                    _repository.MoveFileAcrossFolder(model);
                    message = SetMessages.SetSuccessMessage("File has been moved successfully.");
                    //      _iUserLogRepository.Create((int)ScreenList.BankSetup, "Create", "Create", "Create Bank, Bank Id :" + bank.BankID + ", Bank Name :" + bank.BankName, appSession);

                    //}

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

        public IEnumerable<UserWiseAllFile> GetUserAllFileList(UserWiseFolder model, string filePath)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetUserAllFileList(model,filePath);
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

        public PrescriptionInfo LoadTag(string fileName)
        {
            try
            {
                _dbContext.Open();

                int index = fileName.LastIndexOf('.');
                var fileId = index == -1 ? fileName : fileName.Substring(0, index);

               return _repository.LoadTag(fileId);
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

        public Message InsertTag(PrescriptionInfo model)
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

                    int index = model.UniqueFileName.ToString().LastIndexOf('.');
                    var fileId = index == -1 ? model.UniqueFileName.ToString() : model.UniqueFileName.ToString().Substring(0, index);

                    model.UniqueFileID = Convert.ToInt64(fileId);

                    _repository.InsertTag(model);
                    message = SetMessages.SetSuccessMessage("File has been tagged successfully.");
                    
                    ts.Complete();

                }
                catch (Exception ex)
                {
                    message = SetMessages.SetErrorMessage(ex.Message);
                }
                finally
                {
                    _commonRepository.CreateAwardLog(null, Convert.ToString(model.UniqueFileID), UserReward.AddTag, null);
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

        public IEnumerable<SmartRXMedicineDetails> GetSmartRXMedicineDetails(string prescriptionId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetSmartRXMedicineDetails(prescriptionId);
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

        public IEnumerable<SmartRXInvestigationDetails> GetSmartRXInvestigationDetails(string prescriptionId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetSmartRXInvestigationDetails(prescriptionId);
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
