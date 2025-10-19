using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using PMS.Core.BLL.Prescription.Interfaces;
using PMS.Core.BLL.Prescription.Manager;
using PMS.Core.Models.Prescription;

namespace HealthCareAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SmartRxController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;
        private readonly ISmartRxManager _manager;
        public SmartRxController(IConfiguration configuration, IWebHostEnvironment environment)
        {
            _configuration = configuration;
            _environment = environment;
            _manager = new SmartRxManager();
        }

        public static string key = "smartRx";

        [Route("AddToFavourites")]
        [HttpPost]
        public JsonResult AddToFavourites(Favourites model)
        {
            model.PrescriptionID = Decrypt(model.PrescriptionID);
            var data = _manager.AddToFavourites(model);
            return new JsonResult(data);
        }

        [Route("CreateBugReport")]
        [HttpPost]
        public JsonResult CreateBugReport(Report model)
        {
            if (!string.IsNullOrEmpty(model.PrescriptionID))
            {
                model.PrescriptionID = Decrypt(model.PrescriptionID);
            }
            var data = _manager.CreateBugReport(model);
            return new JsonResult(data);
        }

        [Route("UpdateUserInput")]
        [HttpPost]
        public JsonResult UpdateUserInput(UserInput model)
        
        {
            model.PrescriptionID = Decrypt(model.PrescriptionID);
            var data = _manager.UpdateUserInput(model);
            return new JsonResult(data);
        }

        [Route("GetSmartRXMedicineDetailsWithPrice")]
        [HttpPost]
        public JsonResult GetSmartRXMedicineDetailsWithPrice(UserWiseFolder model)
        {
            var data = _manager.GetSmartRXMedicineDetailsWithPrice(Decrypt(model.FolderName));
            return new JsonResult(data);
        }

        [Route("GetSmartRXInvestigationDetailsWithPrice")]
        [HttpPost]
        public JsonResult GetSmartRXInvestigationDetailsWithPrice(UserWiseFolder model)
        {
            var data = _manager.GetSmartRXInvestigationDetailsWithPrice(Decrypt(model.FolderID), model.FolderName);
            return new JsonResult(data);
        }

        [Route("GetSmartRXVitals")]
        [HttpPost]
        public JsonResult GetSmartRXVitals(UserWiseFolder model)
        {
            var data = _manager.GetSmartRXVitals(Decrypt(model.FolderName));
            return new JsonResult(data);
        }

        [Route("GetTestCenterByKeyword")]
        [HttpPost]
        public JsonResult GetTestCenterByKeyword(UserWiseFolder model)
        {
            var data = _manager.GetTestCenterByKeyword(model.FolderName);
            return new JsonResult(data);
        }

        [Route("GetMyDoctors")]
        [HttpPost]
        public JsonResult GetMyDoctors(UserWiseFolder model)
        {
            var data = _manager.GetMyDoctors(Decrypt(model.FolderName));
            return new JsonResult(data);
        }

        [Route("GetMyVisitsByDoctors")]
        [HttpPost]
        public JsonResult GetMyVisitsByDoctors(UserWiseFolder model)
        {
            var data = _manager.GetMyVisitsByDoctors(Decrypt(model.FolderName), model.Description);
            return new JsonResult(data);
        }

        [Route("GetMyVisits")]
        [HttpPost]
        public JsonResult GetMyVisits(UserWiseFolder model)
        {
            var data = _manager.GetMyVisits(Decrypt(model.FolderName));
            return new JsonResult(data);
        }

        [Route("GetMedicineInfo")]
        [HttpPost]
        public JsonResult GetMedicineInfo(UserWiseFolder model)
        {
            var data = _manager.GetMedicineInfo(model.FolderName);
            return new JsonResult(data);
        }

        [Route("GetAllTestCenter")]
        [HttpPost]
        public JsonResult GetAllTestCenter()
        {
            var data = _manager.GetAllTestCenter();
            return new JsonResult(data);
        }

        [Route("GetSpecificMedicineDetails")]
        [HttpPost]
        public JsonResult GetSpecificMedicineDetails(UserWiseFolder model)
        {
            var data = _manager.GetSpecificMedicineDetails(model.FolderName);
            return new JsonResult(data);
        }

        [Route("GetMedicineFAQ")]
        [HttpPost]
        public JsonResult GetMedicineFAQ(UserWiseFolder model)
        {
            var data = _manager.GetMedicineFAQ(model.FolderName);
            return new JsonResult(data);
        }

        [Route("GetLabFAQ")]
        [HttpPost]
        public JsonResult GetLabFAQ(UserWiseFolder model)
        {
            var data = _manager.GetLabFAQ(model.FolderName);
            return new JsonResult(data);
        }

        [Route("GetMedicineDetailsByGeneric")]
        [HttpPost]
        public JsonResult GetMedicineDetailsByGeneric(UserWiseFolder model)
        {
            var data = _manager.GetMedicineDetailsByGeneric(model.FolderName, model.Description, Convert.ToInt32(model.FolderID), model.UserID);
            return new JsonResult(data);
        }

        [Route("GetRxSummary")]
        [HttpPost]
        public JsonResult GetRxSummary(UserWiseFolder model)
        {
            var data = _manager.GetRxSummary(Decrypt(model.FolderName));
            return new JsonResult(data);
        }

        [Route("GetLabComparisonOverall")]
        [HttpPost]
        public JsonResult GetLabComparisonOverall(UserWiseFolder model)
        {
            var data = _manager.GetLabComparisonOverall(model.FolderName);
            return new JsonResult(data);
        }

        [Route("GetLabComparisonTest")]
        [HttpPost]
        public JsonResult GetLabComparisonTest(UserWiseFolder model)
        {
            var data = _manager.GetLabComparisonTest(Decrypt(model.FolderID), model.FolderName);
            return new JsonResult(data);
        }

        [Route("GetAllLabComparisonTest")]
        [HttpPost]
        public JsonResult GetAllLabComparisonTest(UserWiseFolder model)
        {
            var data = _manager.GetAllLabComparisonTest(Decrypt(model.FolderID), model.FolderName);
            return new JsonResult(data);
        }

        [Route("GetMyFavouriteMedicines")]
        [HttpPost]
        public JsonResult GetMyFavouriteMedicines(UserWiseFolder model)
        {
            var data = _manager.GetMyFavouriteMedicines(Decrypt(model.FolderID), model.FolderName);
            return new JsonResult(data);
        }

        [Route("GetMyFavouriteLabs")]
        [HttpPost]
        public JsonResult GetMyFavouriteLabs(UserWiseFolder model)
        {
            var data = _manager.GetMyFavouriteLabs(Decrypt(model.FolderID), model.FolderName);
            return new JsonResult(data);
        }

        [Route("GetAllVitals")]
        [HttpPost]
        public JsonResult GetAllVitals()
        {
            var data = _manager.GetAllVitals();
            return new JsonResult(data);
        }

        [Route("GetVitalDetails")]
        [HttpPost]
        public JsonResult GetVitalDetails(UserWiseFolder model)
        {
            var data = _manager.GetVitalDetails(model.FolderName);
            return new JsonResult(data);
        }

        [Route("AddVitals")]
        [HttpPost]
        public JsonResult AddVitals(Vitals model)
        {
            model.PrescriptionID = Decrypt(model.PrescriptionID);
            var data = _manager.AddVitals(model);
            return new JsonResult(data);
        }

        [Route("GetSmartRxChart")]
        [HttpPost]
        public JsonResult GetSmartRxChart(UserWiseFolder model)
        {
            var data = _manager.GetSmartRxChart(Decrypt(model.FolderName));
            return new JsonResult(data);
        }

        [Route("GetCenterDetails")]
        [HttpPost]
        public JsonResult GetCenterDetails(UserWiseFolder model)
        {
            var data = _manager.GetCenterDetails(model.FolderName);
            return new JsonResult(data);
        }

        [Route("GetSmartRxConfiguration")]
        [HttpPost]
        public JsonResult GetSmartRxConfiguration(UserWiseFolder model)
        {
            var data = _manager.GetSmartRxConfiguration(Decrypt(model.FolderName));
            return new JsonResult(data);
        }

        [Route("DeleteVital")]
        [HttpPost]
        public JsonResult DeleteVital(UserWiseFolder model)
        {
            var data = _manager.DeleteVital(Decrypt(model.FolderName), model.Description);
            return new JsonResult(data);
        }

        [Route("GetMedicineQuantity")]
        [HttpPost]
        public JsonResult GetMedicineQuantity(UserWiseFolder model)
        {
            var data = _manager.GetMedicineQuantity(Decrypt(model.FolderName), model.Description);
            return new JsonResult(data);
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