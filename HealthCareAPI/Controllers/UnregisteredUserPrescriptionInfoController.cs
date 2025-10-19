using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using PMS.Core.BLL.Prescription.Interfaces;
using PMS.Core.BLL.Prescription.Manager;
using PMS.Core.Models.Prescription;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace HealthCareAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UnregisteredUserPrescriptionInfoController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;
        private readonly IUnregisteredUserPrescriptionInfoManager _manager;
        public UnregisteredUserPrescriptionInfoController(IConfiguration configuration, IWebHostEnvironment environment)
        {
            _configuration = configuration;
            _environment = environment;
            _manager = new UnregisteredUserPrescriptionInfoManager();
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

                _manager.CreateFileSequence(uniqueFileId, physicalPath);

                System.IO.File.WriteAllBytes(physicalPath, binData);

                var fileInfo = new { FileName = fileName, UniqueFileId = uniqueFileId, UniqueFileName = uniqueFileName, FilePath = physicalPath };

                return new JsonResult(fileInfo);
                //var httpRequest = Request.Form;
                //var postedFile = httpRequest.Files[0];
                //string fileName = postedFile.FileName;
                //string fileExtension = Path.GetExtension(fileName);
                //Int64 uniqueFileId = _manager.GetNewUniqueFileID();
                //string uniqueFileName = uniqueFileId.ToString() + fileExtension;
                //var physicalPath = _environment.ContentRootPath + "/Photos/" + uniqueFileName;

                //_manager.CreateFileSequence(uniqueFileId, physicalPath);

                //using (var stream = new FileStream(physicalPath, FileMode.Create))
                //{
                //    postedFile.CopyTo(stream);
                //}

                //var fileInfo = new { FileName = fileName, UniqueFileId = uniqueFileId, UniqueFileName = uniqueFileName };

                //return new JsonResult(fileInfo);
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
            var resp = _manager.Create(prescription);
            return new JsonResult(resp);
        }

        //[Route("SaveFile")]
        //[HttpPost]
        //public JsonResult SaveFile()
        //{
        //    try
        //    {
        //        var httpRequest = Request.Form;
        //        var postedFile = httpRequest.Files[0];
        //        string fileName = postedFile.FileName;                
        //        string fileExtension= Path.GetExtension(fileName);
        //        Int64 uniqueFileId = _manager.GetNewUniqueFileID();
        //        string uniqueFileName = uniqueFileId.ToString() + fileExtension;
        //        var physicalPath = _environment.ContentRootPath + "/Photos/" + uniqueFileName;

        //        _manager.CreateFileSequence(uniqueFileId, physicalPath);

        //        using (var stream = new FileStream(physicalPath, FileMode.Create))
        //        {
        //            postedFile.CopyTo(stream);
        //        }

        //        var fileInfo = new { FileName = fileName, UniqueFileId = uniqueFileId, UniqueFileName = uniqueFileName };

        //        return new JsonResult(fileInfo);
        //    }
        //    catch (Exception ex)
        //    {
        //        return new JsonResult("no_image.jpg");
        //    }
        //}
    }
}
