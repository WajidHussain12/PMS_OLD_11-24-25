using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PMS.App_Start;

namespace WebApplication1
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
            DataRepository.Sql_Helper.conStr = ConfigurationExtensions.GetConnectionString(this.Configuration, "PMSConnectionString");
            DataRepository.Sql_Helper.billingConStr = ConfigurationExtensions.GetConnectionString(this.Configuration, "Central_Billing");
            DataRepository.Sql_Helper.kycConStr = ConfigurationExtensions.GetConnectionString(this.Configuration, "KYCConnection"); // NEW KYC
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            //services.AddControllersWithViews();
            //services.AddRazorPages().AddRazorRuntimeCompilation();
            //services.AddControllers(options =>{ options.RespectBrowserAcceptHeader = true; });// false by default 
            services.AddCors(o => o.AddPolicy("MyPolicy", builder =>
            {
                builder.WithOrigins("https://localhost")
                       .AllowAnyMethod()
                       .AllowAnyHeader();
                builder.WithOrigins("http://localhost")
                       .AllowAnyMethod()
                       .AllowAnyHeader();
                builder.WithOrigins("http://leopardscourier.com/pk/")
                       .AllowAnyMethod()
                       .AllowAnyHeader();
                builder.WithOrigins("https://www.leopardscourier.com")
                       .AllowAnyMethod()
                       .AllowAnyHeader();
                builder.WithOrigins("https://leopards.com.pk")
                       .AllowAnyMethod()
                       .AllowAnyHeader();
                builder.WithOrigins("http://leopards.com.pk")
                       .AllowAnyMethod()
                       .AllowAnyHeader();
                builder.WithOrigins("http://172.16.0.70")
                       .AllowAnyMethod()
                       .AllowAnyHeader();
                builder.WithOrigins("http://172.16.1.84")
                       .AllowAnyMethod()
                       .AllowAnyHeader();

            }));

            services.AddDistributedMemoryCache();

            services.AddSession(options =>
            {
                options.Cookie.Name = "PMS_Session";
                options.IdleTimeout = TimeSpan.FromMinutes(25);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            services.AddControllersWithViews(config =>
            {
                config.Filters.Add(new UserAuthentication());
            });

            services.AddRazorPages();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
           // app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            //  services.AddMvc().AddRazorOptions(options => options.AllowRecompilingViewsOnFileChange = true);
            app.UseCors("MyPolicy");

            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSession();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Login}/{action=Index}/{id?}");
            });
        }
    }
}
