using Microsoft.Ajax.Utilities;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PMS.Core.BLL.Security.Interfaces;
using PMS.Core.BLL.Security.Manager;
using PMS.Core.Models.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Helpers;

namespace HealthCareAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserSignUpController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;
        private readonly IUserSignUpManager _manager;
        public UserSignUpController(IConfiguration configuration, IWebHostEnvironment environment)
        {
            _configuration = configuration;
            _environment = environment;
            _manager = new UserSignUpManager();
        }

        [HttpPost]
        public JsonResult Post(UserSignUp userSignUpInfo)
        {
            var data = _manager.Create(userSignUpInfo);
            return new JsonResult(data);
        }

        [Route("UserSignUpForGoogleLogIn")]
        [HttpPost]
        public JsonResult UserSignUpForGoogleLogIn(object model)
        {
            var user = new GoogleUser();
            dynamic array = JsonConvert.DeserializeObject(model.ToString());
            JObject jObject = JObject.Parse(model.ToString());
            user = jObject.ToObject<GoogleUser>();
            var data = _manager.UserSignUpForGoogleLogIn(user);
            return new JsonResult(data);
        }

        [Route("UpdateProfile")]
        [HttpPost]
        public JsonResult UpdateProfile(UserSignUp userSignUpInfo)
        {
            var data = _manager.UpdateProfile(userSignUpInfo);
            return new JsonResult(data);
        }

        [Route("ValidateOTP")]
        [HttpPost]
        public JsonResult ValidateOTP(UserSignUp userSignUpInfo)
        {
            var data = _manager.ValidateOTP(userSignUpInfo);
            return new JsonResult(data);

        }

        [Route("SaveUnregisteredUserDataFromStorage")]
        [HttpPost]
        public JsonResult SaveUnregisteredUserDataFromStorage(UserSignUp model)
        {
            var a = model.UserFullName;


            var b = System.Text.Json.JsonSerializer.Deserialize<List<UserSignUp>>(a);

            return new JsonResult(a);

        }
    }
}