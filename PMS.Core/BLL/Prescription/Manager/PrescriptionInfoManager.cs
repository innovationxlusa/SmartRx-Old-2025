using PMS.Core.BLL.Prescription.Interfaces;
using PMS.Core.Data.Prescription.Interfaces;
using PMS.Core.Data.Prescription.Repositories;
using PMS.Core.Models.Prescription;
using PMS.Core.Utility.Data;
using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace PMS.Core.BLL.Prescription.Manager
{
  public  class PrescriptionInfoManager : BllCommon, IPrescriptionInfoManager
    {
        private readonly IPrescriptionInfoRepository _repository;
        public PrescriptionInfoManager()
        {
            _repository = new PrescriptionInfoRepository(_dbContext);            
        }
        public IEnumerable<PrescriptionInfo> GetAll()
        {
            try
            {
                _dbContext.Open();
                return _repository.GetAll();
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

                    var uniqueFileId = _repository.GetNewUniqueFileID();
                    prescription.UniqueFileID = uniqueFileId;

                    //var info = _repository.Create(bank.CompanyID, bank.BankID);

                    //if (info != null)
                    //{
                      //      var affectedRow = _iBankRepository.Update(bank, appSession);

                        //    message = affectedRow > 0 ? SetMessages.SetSuccessMessage("Bank Update Successfully.") : SetMessages.SetSuccessMessage("Bank Update Failed.");

                          //  _iUserLogRepository.Create((int)ScreenList.BankSetup, "Update", "Create", "Update Bank Information, Bank ID :" + bank.BankID + " Bank Name : " + bank.BankName, appSession);

                        
                    //}
                    //else
                    //{
                            _repository.Create(prescription);
                            message = SetMessages.SetSuccessMessage("Information saved Successfully.");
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
    }
}
