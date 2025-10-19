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
using System.Threading.Tasks;

namespace HealthCareAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrescriptionInfoController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;
        private readonly IPrescriptionInfoManager _manager;
        public PrescriptionInfoController(IConfiguration configuration,IWebHostEnvironment environment)
        {
            _configuration = configuration;
            _environment = environment;
            _manager = new PrescriptionInfoManager();
        }

        [HttpGet]
        public JsonResult Get()
        {
            var data = _manager.GetAll();
            return new JsonResult(data);
        }

        [HttpPost]
        public JsonResult Post(PrescriptionInfo prescription)
        {
            var data = _manager.Create(prescription);
            return new JsonResult(data.CurrentMessage);
        }

        [Route("SaveFile")]
        [HttpPost]
        public JsonResult SaveFile()
        {
            try {
                var httpRequest = Request.Form;
                var postedFile = httpRequest.Files[0];
                string fileName = postedFile.FileName;
                var physicalPath = _environment.ContentRootPath + "/Photos/" + fileName;

                using (var stream = new FileStream(physicalPath, FileMode.Create))
                {
                    postedFile.CopyTo(stream);
                }

                return new JsonResult(fileName);
            }
            catch (Exception) 
            {
                return new JsonResult("no_image.jpg");
            }            
        }
    }
}
