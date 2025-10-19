using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PMS.Core.BLL.Security.Interfaces;
using PMS.Core.BLL.Security.Manager;
using PMS.Core.Models.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HealthCareAPI.Controllers
{
    [AllowAnonymous,Route("api/[controller]")]
    [ApiController]
    public class UserLoginController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;
        private readonly IUserLoginManager _manager;
        public UserLoginController(IConfiguration configuration, IWebHostEnvironment environment)
        {
            _configuration = configuration;
            _environment = environment;
            _manager = new UserLoginManager();
        }

        [HttpPost]
        public JsonResult Post(Login model)
        {
            var data = _manager.DoLogin(model);
            return new JsonResult(data);
        }

        [Route("DoLoginForGoogleUser")]
        [HttpPost]
        public JsonResult DoLoginForGoogleUser(object model)
        {
            var user = new GoogleUser();
            dynamic array = JsonConvert.DeserializeObject(model.ToString());
            JObject jObject = JObject.Parse(model.ToString());
            user = jObject.ToObject<GoogleUser>();
            var data = _manager.DoLoginForGoogleUser(user);
            return new JsonResult(data);
        }

        [Route("GetUserInfo")]
        [HttpPost]
        public JsonResult GetUserInfo(Login model)
        {
            var data = _manager.Get(model);
            return new JsonResult(data);
        }

        [Route("GetActivityRewards")]
        [HttpPost]
        public JsonResult GetActivityRewards(string userId)
        {
            var data = _manager.GetActivityRewards(userId);
            return new JsonResult(data);
        }

        [Route("GetProfileDetails")]
        [HttpPost]
        public JsonResult GetProfileDetails(int userId)
        {
            var data = _manager.GetProfileDetails(userId);
            return new JsonResult(data);
        }

        [Route("GetGoogleUser")]
        [HttpPost]
        public JsonResult GetGoogleUser(object model)
        {
            var user = new GoogleUser();
            dynamic array = JsonConvert.DeserializeObject(model.ToString());
            JObject jObject = JObject.Parse(model.ToString());
            user = jObject.ToObject<GoogleUser>();
            
            var data = _manager.GetGoogleUser(user.id);
            return new JsonResult(data);
        }

        [Route("UpdatePassword")]
        [HttpPost]
        public void UpdatePassword(Login model)
        {
            _manager.UpdatePassword(model.MobileNo);
        }

        

    }
}
