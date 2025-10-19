using PMS.Core.BLL.Security.Interfaces;
using PMS.Core.Data.Security.Interfaces;
using PMS.Core.Data.Security.Repositories;
using PMS.Core.Models.Security;
using PMS.Core.Utility.Data;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;
using System.IO;
using System.Net;
using PMS.Core.Models.Common;

namespace PMS.Core.BLL.Security.Manager
{
    public class UserLoginManager : BllCommon, IUserLoginManager
    {
        private readonly IUserLoginRepository _repository;
        private readonly Random _random = new Random();
        public UserLoginManager()
        {
            _repository = new UserLoginRepository(_dbContext);
        }

        public Message DoLogin(Login model)
        {
            Message message;
            try
            {
                _dbContext.Open();
                var user = _repository.Get(model.MobileNo.Trim());
                if (user != null)
                {
                    if (!user.Password.Equals(model.Password.Trim()))
                    {
                        message = SetMessages.SetErrorMessage("Invalid Mobile No. or Password.");
                        return message;
                    }
                    else
                    {
                        message = SetMessages.SetSuccessMessage();
                    }
                    if (user.Status.Equals(0))
                    {
                        message = SetMessages.SetErrorMessage("Your account is unverified. Please verify.");
                        return message;
                    }
                    if (user.Status.Equals(2))
                    {
                        message = SetMessages.SetErrorMessage("Either your account is in-active or locked");
                        return message;
                    }
                }
                else
                {
                    message = SetMessages.SetErrorMessage("Invalid Mobile No. or Password.");
                }
            }
            //catch (SqlException sqlException)
            //{

            //    message = sqlException.Message.Length >= 100
            //        ? SetMessages.SetErrorMessage(sqlException.Message.Substring(0, 100) == "A network-related or instance-specific error occurred while establishing a connection to SQL Server."
            //        ? "Server connection failure ! Pleace check your server connection...."
            //        : sqlException.Message)
            //        : SetMessages.SetErrorMessage(sqlException.Message);

            //}
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
            finally { _dbContext.Close(); }
            return message;
        }

        public Message DoLoginForGoogleUser(GoogleUser model)
        {
            Message message;
            try
            {
                _dbContext.Open();
                var user = _repository.GetGoogleUser(model.id);
                if (user != null)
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

                    var affectedRow = _repository.UserSignUpForGoogleLogIn(userSIgnUp);
                    if (affectedRow > 0)
                    {
                        message = SetMessages.SetSuccessMessage();
                    }
                    else
                    {
                        message = SetMessages.SetErrorMessage("Invalid Credentials.");
                    }
                }
            }
            //catch (SqlException sqlException)
            //{

            //    message = sqlException.Message.Length >= 100
            //        ? SetMessages.SetErrorMessage(sqlException.Message.Substring(0, 100) == "A network-related or instance-specific error occurred while establishing a connection to SQL Server."
            //        ? "Server connection failure ! Pleace check your server connection...."
            //        : sqlException.Message)
            //        : SetMessages.SetErrorMessage(sqlException.Message);

            //}
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
            finally { _dbContext.Close(); }
            return message;
        }

        public UserSignUp Get(Login model)
        {
            try
            {
                _dbContext.Open();
                return _repository.Get(model.MobileNo);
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

        public UserSignUp GetProfileDetails(int userId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetProfileDetails(userId);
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

        public IEnumerable<CommonModel> GetActivityRewards(string userId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetActivityRewards(userId);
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

        public UserSignUp GetGoogleUser(string userId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetGoogleUser(userId);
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

        public void UpdatePassword(string mobileNo)
        {
            try
            {
                _dbContext.Open();
                var passwordBuilder = new StringBuilder();
                passwordBuilder.Append(RandomNumber(1000, 9999));

                string password = passwordBuilder.ToString();

                if (!string.IsNullOrEmpty(mobileNo))
                {
                    SMSSend("Your verification code for SmartRX is: " + password, mobileNo);
                    _repository.UpdatePassword(mobileNo, password);
                }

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

        public int RandomNumber(int min, int max)
        {
            return 1000;
            //return _random.Next(min, max);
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
    }
}
