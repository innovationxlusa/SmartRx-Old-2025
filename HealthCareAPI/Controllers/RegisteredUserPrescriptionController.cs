using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Configuration;
using PMS.Core.BLL.Prescription.Interfaces;
using PMS.Core.BLL.Prescription.Manager;
using PMS.Core.Models.Prescription;
using PMS.Core.Utility.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Net.Mime;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Imaging;
using System.Security.Cryptography;
using System.Text;

namespace HealthCareAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegisteredUserPrescriptionController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;
        private readonly IRegisteredUserPrescriptionInfoManager _manager;
        public RegisteredUserPrescriptionController(IConfiguration configuration, IWebHostEnvironment environment)
        {
            _configuration = configuration;
            _environment = environment;
            _manager = new RegisteredUserPrescriptionInfoManager();
        }

        public static string key = "smartRx";

        [Route("GetUserFolderList")]
        [HttpPost]
        public JsonResult GetUserFolderList(UserWiseFolder model)
        {
            var data = _manager.GetUserFolderList(model.UserID);
            return new JsonResult(data);
        }

        [Route("GetUserFolderListForSmartRX")]
        [HttpPost]
        public JsonResult GetUserFolderListForSmartRX(UserWiseFolder model)
        {
            var data = _manager.GetUserFolderListForSmartView(model.UserID);
            return new JsonResult(data);
        }

        [Route("AddUserFolder")]
        [HttpPost]
        public JsonResult AddUserFolder(UserWiseFolder model)
        {
            var data = _manager.AddUserFolder(model);
            return new JsonResult(data);
        }

        [Route("EditUserFolder")]
        [HttpPost]
        public JsonResult EditUserFolder(UserWiseFolder model)
        {
            var data = _manager.EditUserFolder(model);
            return new JsonResult(data);
        }


        [Route("SaveFileFromDisk")]
        [HttpPost]
        public JsonResult SaveFileFromDisk(UserWiseFolder model)
        {
            try
            {
                var base64Data = Regex.Match(model.FolderName, @"data:image/(?<type>.+?),(?<data>.+)").Groups["data"].Value;
                var binData = Convert.FromBase64String(base64Data);
                string fileName = "Upload.jpg"; //postedFile.FileName;
                string fileExtension = Path.GetExtension(fileName);
                Int64 uniqueFileId = _manager.GetNewUniqueFileID();
                string uniqueFileName = uniqueFileId.ToString() + fileExtension;
                var physicalPath = _environment.ContentRootPath + "/Photos/" + uniqueFileName;
                var physicalPathFullImage = _environment.ContentRootPath + "/Photos/Original/" + uniqueFileName;
                var physicalPathForThumbnail = _environment.ContentRootPath + "/Photos/Thumbnail/" + uniqueFileName;
                _manager.CreateFileSequence(uniqueFileId, physicalPath);
                System.IO.File.WriteAllBytes(physicalPathFullImage, binData);
                byte[] binDataForImage;
                var image = CreateThumbnail(physicalPathFullImage, 656, 850);
                if (!image.Equals("Thumbnail"))
                {
                    binDataForImage = Convert.FromBase64String(image);
                }
                else
                {
                    binDataForImage = Convert.FromBase64String(base64Data);
                }
                //binDataForImage = Convert.FromBase64String(image);
                //System.IO.File.Delete(physicalPathFullImage);
                System.IO.File.WriteAllBytes(physicalPath, binDataForImage);


                var imgThumbnail = CreateThumbnail(physicalPath, 50, 70);
                byte[] binDataForThumbnail;

                if (!imgThumbnail.Equals("Thumbnail"))
                {
                    binDataForThumbnail = Convert.FromBase64String(imgThumbnail);
                }
                else
                {
                    binDataForThumbnail = Convert.FromBase64String(base64Data);
                }
                
                System.IO.File.WriteAllBytes(physicalPathForThumbnail, binDataForThumbnail);
                var fileInfo = new { FileName = fileName, UniqueFileId = uniqueFileId, UniqueFileName = uniqueFileName, FilePath = physicalPath };
                return new JsonResult(fileInfo);
            }
            catch (Exception ex)
            {
                return new JsonResult("no_image.jpg");
            }
        }

        [Route("SaveFileFromCamera")]
        [HttpPost]
        public JsonResult SaveFileFromCamera(UserWiseFolder model)
        {
            try
            {
                var base64Data = Regex.Match(model.FolderName, @"data:image/(?<type>.+?),(?<data>.+)").Groups["data"].Value;
                var binData = Convert.FromBase64String(base64Data);
                string fileName = "Upload.jpg"; //postedFile.FileName;
                string fileExtension = Path.GetExtension(fileName);
                Int64 uniqueFileId = _manager.GetNewUniqueFileID();
                string uniqueFileName = uniqueFileId.ToString() + fileExtension;
                var physicalPath = _environment.ContentRootPath + "/Photos/" + uniqueFileName;
                _manager.CreateFileSequence(uniqueFileId, physicalPath);
                System.IO.File.WriteAllBytes(physicalPath, binData);
                var fileInfo = new { FileName = fileName, UniqueFileId = uniqueFileId, UniqueFileName = uniqueFileName };
                return new JsonResult(fileInfo);
            }
            catch (Exception ex)
            {
                return new JsonResult("no_image.jpg");
            }
        }

        [HttpPost]
        public JsonResult Post(PrescriptionInfo prescription)
        {
            var data = _manager.Create(prescription);
            return new JsonResult(data);
        }

        [Route("GetUserFileList")]
        [HttpPost]
        public JsonResult GetUserFileList(UserWiseFolder model)
        {
            var filePath = _environment.ContentRootPath + "/Photos/";
            var data = _manager.GetUserFileList(model, filePath);
            return new JsonResult(data);
        }

        [Route("GetUserFileListForSmartRX")]
        [HttpPost]
        public JsonResult GetUserFileListForSmartRX(UserWiseFolder model)
        {
            var filePath = _environment.ContentRootPath + "/Photos/";
            var data = _manager.GetUserFileListForSmartView(model, filePath);
            return new JsonResult(data);
        }

        [HttpGet]
        [Route("DownloadFile")]
        public async Task<IActionResult> DownloadFile([FromQuery] string file)
        {
            //var uploads = Path.Combine(_hostingEnvironment.WebRootPath, "uploads");
            var filePath = _environment.ContentRootPath + "/Photos/" + file; //Path.Combine(uploads, file);
            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var memory = new MemoryStream();
            using (var stream = new FileStream(filePath, FileMode.Open))
            {
                await stream.CopyToAsync(memory);
            }
            memory.Position = 0;

            return File(memory, GetContentType(filePath), file);
        }

        private string GetContentType(string path)
        {
            var provider = new FileExtensionContentTypeProvider();
            string contentType;
            if (!provider.TryGetContentType(path, out contentType))
            {
                contentType = "application/octet-stream";
            }
            return contentType;
        }

        [Route("DeleteFile")]
        [HttpPost]
        public JsonResult DeleteFile(string fileName)
        {
            var data = _manager.DeleteFile(fileName);
            return new JsonResult(data);
        }

        [Route("UpdateSmartRxRequest")]
        [HttpPost]
        public JsonResult UpdateSmartRxRequest(string prescriptionId)
        {
            var data = _manager.UpdateSmartRxRequest(prescriptionId);
            return new JsonResult(data);
        }

        [Route("DeleteFolder")]
        [HttpPost]
        public JsonResult DeleteFolder(Int64 folderId)
        {
            var data = _manager.DeleteFolder(folderId);
            return new JsonResult(data);
        }

        [Route("MoveFileAcrossFolder")]
        [HttpPost]
        public JsonResult MoveFileAcrossFolder(PrescriptionInfo model)
        {
            var data = _manager.MoveFileAcrossFolder(model);
            return new JsonResult(data);
        }

        [Route("GetUserAllFileList")]
        [HttpPost]
        public JsonResult GetUserAllFileList(UserWiseFolder model)
        {
            var filePath = _environment.ContentRootPath + "/Photos/";
            var data = _manager.GetUserAllFileList(model, filePath);
            return new JsonResult(data);
        }

        [Route("LoadTag")]
        [HttpPost]
        public JsonResult LoadTag(string fileName)
        {
            var data = _manager.LoadTag(fileName);
            return new JsonResult(data);
        }

        [Route("InsertTag")]
        [HttpPost]
        public JsonResult InsertTag(PrescriptionInfo model)
        {
            var data = _manager.InsertTag(model);
            return new JsonResult(data);
        }

        [Route("GetSmartRXMaster")]
        [HttpPost]
        public JsonResult GetSmartRXMaster(UserWiseFolder model)
        {
            var data = _manager.GetSmartRXMaster(Decrypt(model.FolderName));
            return new JsonResult(data);
        }

        [Route("GetSmartRXMedicineDetails")]
        [HttpPost]
        public JsonResult GetSmartRXMedicineDetails(UserWiseFolder model)
        {
            var data = _manager.GetSmartRXMedicineDetails(Decrypt(model.FolderName));
            return new JsonResult(data);
        }

        [Route("GetSmartRXInvestigationDetails")]
        [HttpPost]
        public JsonResult GetSmartRXInvestigationDetails(UserWiseFolder model)
        {
            var data = _manager.GetSmartRXInvestigationDetails(Decrypt(model.FolderName));
            return new JsonResult(data);
        }

        [Route("SendMail")]
        [HttpPost]
        public JsonResult SendMail(MailInfo model)
        {
            Message msg = new Message();
            var filePath = _environment.ContentRootPath + "/Photos/" + model.AttachedFileName;
            if (System.IO.File.Exists(filePath))
            {
                if (!string.IsNullOrEmpty(model.MailTo))
                {
                    SendEmail(model.MailTo, model.MailSubject, model.MailBody, filePath, false, string.Empty);
                    msg = SetMessages.SetSuccessMessage("Mail Sent Successfully.");
                }
            }
            return new JsonResult(msg);
        }

        public bool SendEmail(string receiverEmail, string subject, string body, string attachmentFilePath = "", bool encryptionRequired = false, string pass = null)
        {

            if (string.IsNullOrEmpty(receiverEmail))
            {
                return false;
            }

            try
            {
                var smtpServer = new Smtp();
                smtpServer.Port = 587;
                smtpServer.Server = "smtp.gmail.com";
                smtpServer.UserName = "smartRX.InnovationXL@gmail.com";
                smtpServer.Password = "smartRX1123@";
                smtpServer.SenderMail = "smartRX.InnovationXL@gmail.com";
                smtpServer.EnableSsl = true;
                smtpServer.SenderName = "SmartRX";


                if (smtpServer == null) { return false; }

                var smtpClient = new SmtpClient(smtpServer.Server);
                smtpClient.Port = smtpServer.Port;
                if (!smtpServer.UseDefaultCredentials)
                {
                    smtpServer.UseDefaultCredentials = false;

                    if (!string.IsNullOrEmpty(smtpServer.UserName) && !string.IsNullOrEmpty(smtpServer.Password))
                    {
                        smtpClient.Credentials = new NetworkCredential(smtpServer.UserName, smtpServer.Password);
                    }
                }
                else
                {
                    smtpServer.UseDefaultCredentials = true;
                }
                smtpClient.EnableSsl = smtpServer.EnableSsl;



                var mail = new MailMessage();

                if (!string.IsNullOrEmpty(smtpServer.SenderName))
                {
                    mail.From = new MailAddress(smtpServer.SenderMail, smtpServer.SenderName);
                }
                else
                {
                    mail.From = new MailAddress(smtpServer.SenderMail);
                }
                mail.To.Add(receiverEmail);
                mail.Subject = subject;
                mail.Body = body;
                mail.IsBodyHtml = true;
                mail.DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure;

                if (!string.IsNullOrEmpty(attachmentFilePath))
                {
                    mail.Attachments.Add(new Attachment(attachmentFilePath));
                }
                smtpClient.Send(mail);
                //var caller = new AsyncMethodCaller(SendMailInSeperateThread);
                //var callbackHandler = new AsyncCallback(AsyncCallback);
                //caller.BeginInvoke(mail, smtpClient, callbackHandler, null);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private delegate void AsyncMethodCaller(MailMessage message, SmtpClient smtpClient);

        private void SendMailInSeperateThread(MailMessage message, SmtpClient smtpClient)
        {
            try
            {
                var client = new SmtpClient();
                client.Host = smtpClient.Host;
                client.Port = smtpClient.Port;
                client.Credentials = smtpClient.Credentials;
                client.EnableSsl = smtpClient.EnableSsl;
                client.Send(message);
                client.Dispose();
                message.Dispose();
            }
            catch (Exception e)
            {
                var error = e.Message;
            }
        }

        //private void AsyncCallback(IAsyncResult ar)
        //{
        //    try
        //    {
        //        var result = (AsyncResult)ar;
        //        var caller = (AsyncMethodCaller)result.AsyncDelegate;
        //        caller.EndInvoke(ar);
        //    }
        //    catch (Exception e)
        //    {
        //        var error = e.Message;
        //    }
        //}
     
        
        
        public String CreateThumbnail(string filename, int width, int height)
        {

            Bitmap bmpOut = null;
            string SigBase64 = String.Empty;
            try
            {
                Bitmap loBMP = new Bitmap(filename);
                ImageFormat loFormat = loBMP.RawFormat;

                decimal lnRatio;
                int lnNewWidth = 0;
                int lnNewHeight = 0;

                //*** If the image is smaller than a thumbnail just return it
                if (loBMP.Width < width && loBMP.Height < height)
                    return "Thumbnail";

                if (loBMP.Width > loBMP.Height)
                {
                    lnRatio = (decimal)width / loBMP.Width;
                    lnNewWidth = width;
                    decimal lnTemp = loBMP.Height * lnRatio;
                    lnNewHeight = (int)lnTemp;
                }

                else
                {
                    lnRatio = (decimal)height / loBMP.Height;
                    lnNewHeight = height;
                    decimal lnTemp = loBMP.Width * lnRatio;
                    lnNewWidth = (int)lnTemp;

                }

                bmpOut = new Bitmap(lnNewWidth, lnNewHeight);
                Graphics g = Graphics.FromImage(bmpOut);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.FillRectangle(Brushes.White, 0, 0, lnNewWidth, lnNewHeight);
                g.DrawImage(loBMP, 0, 0, lnNewWidth, lnNewHeight);

                MemoryStream ms = new MemoryStream();
                bmpOut.Save(ms, ImageFormat.Jpeg);
                byte[] byteImage = ms.ToArray();
                SigBase64 = Convert.ToBase64String(byteImage);

                loBMP.Dispose();
            }
            catch
            {
                return null;
            }
            //return  bmpOut;
            return SigBase64;
        }

        public static string Decrypt(string cipherText)
        {
            string password = key;
            byte[] cipherBytes = Convert.FromBase64String(cipherText);
            using (Aes encryptor = Aes.Create())
            {
                var salt = cipherBytes.Take(16).ToArray();
                var iv = cipherBytes.Skip(16).Take(16).ToArray();
                var encrypted = cipherBytes.Skip(32).ToArray();
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(password, salt, 100);
                encryptor.Key = pdb.GetBytes(32);
                encryptor.Padding = PaddingMode.PKCS7;
                encryptor.Mode = CipherMode.CBC;
                encryptor.IV = iv;
                using (MemoryStream ms = new MemoryStream(encrypted))
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Read))
                    {
                        using (var reader = new StreamReader(cs, Encoding.UTF8))
                        {
                            return reader.ReadToEnd();
                        }
                    }
                }
            }
        }
    }
}
