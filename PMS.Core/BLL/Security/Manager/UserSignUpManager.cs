using PMS.Core.BLL.Security.Interfaces;
using PMS.Core.Data.Security.Interfaces;
using PMS.Core.Data.Security.Repositories;
using PMS.Core.Models.Prescription;
using PMS.Core.Models.Security;
using PMS.Core.Utility.Data;
using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;
using System.IO;
using System.Net;
using PMS.Core.Data.Common.Interfaces;
using PMS.Core.Data.Common.Repositories;
using PMS.Core.Models.Common;

namespace PMS.Core.BLL.Security.Manager
{
    public class UserSignUpManager : BllCommon, IUserSignUpManager
    {
        private readonly IUserSignUpRepository _repository;
        private readonly ICommonRepository _commonRepository;
        private readonly Random _random = new Random();
        public UserSignUpManager()
        {
            _repository = new UserSignUpRepository(_dbContext);
            _commonRepository = new CommonRepository(_dbContext);
        }

        public Message Create(UserSignUp model)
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

                    var passwordBuilder = new StringBuilder();
                    passwordBuilder.Append(RandomNumber(1000, 9999));

                    model.Password = passwordBuilder.ToString();
                    model.Status = 0;

                    var folderModel = new UserWiseFolder();
                    folderModel.FolderName = "Primary";
                    folderModel.Description = "Default Folder";
                    folderModel.UserID = model.UserID.ToString();

                    var info = _repository.Get(model.MobileNo);

                    if (info != null)
                    {
                        message = SetMessages.SetErrorMessage("Mobile Number already exists. Please try another.");
                    }
                    else
                    {
                        _repository.Create(model);
                        _repository.AddUserFolder(folderModel, model);
                        SMSSend("Your verification code for SmartRX is: " + model.Password, model.MobileNo);
                        message = SetMessages.SetSuccessMessage("Account has been created Successfully.");
                        //    _iUserLogRepository.Create((int)ScreenList.BankSetup, "Create", "Create", "Create Bank, Bank Id :" + bank.BankID + ", Bank Name :" + bank.BankName, appSession);

                    }

                    ts.Complete();

                }
                catch (Exception ex)
                {
                    message = SetMessages.SetErrorMessage(ex.Message);
                }
                finally
                {
                    _commonRepository.CreateAwardLog(model.UserID.ToString(), null, UserReward.UserRegistration, null);
                    _dbContext.Close();
                }
                return message;
            }
        }

        public Message UserSignUpForGoogleLogIn(GoogleUser model)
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
                    
                    var info = _repository.GetGoogleUser(model.id);

                    if (info != null)
                    {
                        message = SetMessages.SetSuccessMessage();
                    }
                    else
                    {
                        var userSIgnUp = new UserSignUp();
                        userSIgnUp.GoogleLoginID = model.id;
                        userSIgnUp.UserFullName = model.name;
                        userSIgnUp.Status = 1;
                        userSIgnUp.Password = Convert.ToString(model.id);

                        var folderModel = new UserWiseFolder();
                        folderModel.FolderName = "Primary";
                        folderModel.Description = "Default Folder";
                        folderModel.UserID = userSIgnUp.UserID.ToString();
                        _repository.UserSignUpForGoogleLogIn(userSIgnUp);
                        _repository.AddUserFolder(folderModel, userSIgnUp);
                        message = SetMessages.SetSuccessMessage();
                    }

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

        public Message UpdateProfile(UserSignUp model)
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

                    var affectedRow = 0;
                    affectedRow = _repository.UpdateProfile(model);
                    if (affectedRow > 0)
                    {
                        message = SetMessages.SetSuccessMessage("Information Updated Successfully.");
                    }
                    else
                    {
                        message = SetMessages.SetErrorMessage("Information Update Failed.");
                    }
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

        public int RandomNumber(int min, int max)
        {
            //return _random.Next(min, max);
            return 1000;
        }

        static void SMSSend(string messsage, string number)
        {

            String userid = "rafat.khan"; //Your Login ID
            String password = "VFRYMZ54"; //Your Password
                                          //Recipient Phone Number multiple number must be separated by comma
            String message = System.Uri.EscapeUriString(messsage);

            // Create a request using a URL that can receive a post.   
            WebRequest request = WebRequest.Create("http://66.45.237.70/api.php");
            // Set the Method property of the request to POST.  
            request.Method = "POST";
            // Create POST data and convert it to a byte array.  
            string postData = "username=" + userid + "&password=" + password + "&number=" + number + "&message=" + message;
            byte[] byteArray = Encoding.UTF8.GetBytes(postData);
            // Set the ContentType property of the WebRequest.  
            request.ContentType = "application/x-www-form-urlencoded";
            // Set the ContentLength property of the WebRequest.  
            request.ContentLength = byteArray.Length;
            // Get the request stream.  
            Stream dataStream = request.GetRequestStream();
            // Write the data to the request stream.  
            dataStream.Write(byteArray, 0, byteArray.Length);
            // Close the Stream object.  
            dataStream.Close();
            // Get the response.  
            WebResponse response = request.GetResponse();
            // Display the status.  
            Console.WriteLine(((HttpWebResponse)response).StatusDescription);
            // Get the stream containing content returned by the server.  
            dataStream = response.GetResponseStream();
            // Open the stream using a StreamReader for easy access.  
            StreamReader reader = new StreamReader(dataStream);
            // Read the content.  
            string responseFromServer = reader.ReadToEnd();
            // Display the content.  
            Console.WriteLine(responseFromServer);
            // Clean up the streams.  
            reader.Close();
            dataStream.Close();
            response.Close();

        }

        public Message ValidateOTP(UserSignUp model)
        {
            Message message;
            try
            {
                _dbContext.Open();
                var data = _repository.ValidateOTP(model);
                if (data == null)
                {
                    message = SetMessages.SetErrorMessage("Invalid OTP. Please check your message.");
                }
                else if (DateTime.Now > Convert.ToDateTime(data.PasswordSetDate).AddMinutes(30))
                {
                    message = SetMessages.SetErrorMessage("OTP has been expired. Please click resend for a new OTP.");
                }
                else if (!model.Password.Trim().Equals(data.Password))
                {
                    message = SetMessages.SetErrorMessage("Invalid OTP. Please check your message.");
                }
                else
                {
                    _repository.ActivateUser(model);
                    message = SetMessages.SetSuccessMessage("Your account has been successfully activated.");
                }
                return message;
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
