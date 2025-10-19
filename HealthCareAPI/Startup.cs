using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json.Serialization;
using PMS.Core.Utility.Data;
using Microsoft.Extensions.FileProviders;
using System.IO;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;

namespace HealthCareAPI
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            //Enable Cors
            services.AddCors(c =>
            {
                c.AddPolicy("AllowOrigin", Options => Options.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
            });

            //Json Serializer
            services.AddControllersWithViews()
                .AddNewtonsoftJson(options =>
                options.SerializerSettings.ReferenceLoopHandling = Newtonsoft
                .Json.ReferenceLoopHandling.Ignore)
                .AddNewtonsoftJson(options => options.SerializerSettings.ContractResolver
                = new DefaultContractResolver());                

            services.AddControllers();

            services.Configure<FormOptions>(o => {
                o.ValueLengthLimit = int.MaxValue;
                o.MultipartBodyLengthLimit = int.MaxValue;
                o.MemoryBufferThreshold = int.MaxValue;
            });

            DatabaseConfiguration.DatabaseProvider = "Microsoft.Data.SqlClient";
            DatabaseConfiguration.EntityProvider = "Microsoft.Data.EntityClient";
            DatabaseConfiguration.ServerName = "SHAHANAZ\\SQLEXPRESS";// "192.168.0.242";// "192.168.40.43";//"SQL5066.site4now.net";  "192.168.0.242";// 
            DatabaseConfiguration.DatabaseName = "DB_A6F4CB_innovationXL"; //"DB_A6F4CB_UserAPI";
            var userId = "sa";// "DB_A6F4CB_innovationXL_admin"; //"DB_A6F4CB_UserAPI_admin";
            var password = "sa12345678";// "El@112233#";
            DatabaseConfiguration.UserId = userId;
            DatabaseConfiguration.Password = password;

            DatabaseConfiguration.ConnectionString= @"server =" + DatabaseConfiguration.ServerName +
                  "; database = " + DatabaseConfiguration.DatabaseName + "; uid=" + DatabaseConfiguration.UserId +
                  "; pwd=" + DatabaseConfiguration.Password + ";";
            AppDbConnection.ConnectionString = DatabaseConfiguration.ConnectionString;

            services.AddAuthentication(options =>
            {
                options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            })
            .AddCookie(options =>
            {
                options.LoginPath = "/account/google-login"; // Must be lowercase
            })
            .AddGoogle(options =>
            {
                options.ClientId = "318484320693-2drl70bla0cs1ini6l88l3ir8tv5c96p.apps.googleusercontent.com";
                options.ClientSecret = "4BXyyspZWHJWjSmJ6rYt_faq";
                options.CallbackPath = new PathString("/signin-google");
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.UseCors(Options => Options.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseRouting();
            app.UseAuthorization();
            app.UseAuthentication();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider=new PhysicalFileProvider(
                    Path.Combine(Directory.GetCurrentDirectory(),"Photos")),
                    RequestPath="/Photos"
            });
        }

    }
}
