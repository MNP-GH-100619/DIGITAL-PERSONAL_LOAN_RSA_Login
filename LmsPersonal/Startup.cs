using LMSAPI.V1.BLL;
using LMSAPI.V1.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.Swagger;
using Swashbuckle.Swagger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace LMSAPI
{
    public class Startup
    {
        string[] corsOrigin = { "http://localhost:21314", "http://localhost:4200", "http://localhost:5000" };
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddCors(options =>
            {
                // options.AddPolicy("fiver",
                //   policy => policy.WithOrigins(corsOrigin)
                //  .AllowAnyOrigin().AllowAnyHeader()
                //.AllowAnyMethod().AllowAnyOrigin().AllowCredentials()
                //);
                options.AddPolicy("fiver",
                    policy => policy.WithOrigins(corsOrigin).AllowAnyHeader()
               .AllowAnyMethod().AllowCredentials());
            });
            //services.AddMvc(options =>
            //{
            //    options.Filters.Add(new CorsAuthorizationFilterFactory("fiver"));

            //});
            services.AddControllers();

            services.AddSwaggerGen(options =>
            {

                //options.SwaggerDoc("v1", new Info
                //{
                //    Version = "v1",
                //    Title = "My API",
                //    Description = "My First ASP.NET Core Web API",
                //    TermsOfService = "None",
                //   // Contact = new Contact() { Name = "Talking Dotnet", Email = "contact@talkingdotnet.com", Url = "www.talkingdotnet.com" }
                //});
                //swagger added for documentation

                //options.SwaggerDoc("v1", new Info { Title = "My API", Version = "v1" });
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "My API",
                    Version = "v1"
                });


                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "Enter JWT token",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT"
                });

                options.AddSecurityRequirement(document =>
                    new OpenApiSecurityRequirement
                    {
            {
                new OpenApiSecuritySchemeReference(
                    "Bearer",
                    document
                ),
                new List<string>()
            }
                    });

                //options.AddSecurityDefinition("Bearer", new ApiKeyScheme
                //{
                //    Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
                //    Name = "Authorization",
                //    In = "header",
                //    Type = "apiKey"
                //});
                //options.AddSecurityRequirement(new Dictionary<string, IEnumerable<string>>
                //{
                //    { "Bearer", new string[] { } }
                //});

            });
            services.AddMvc();
           
            services.AddSingleton<IConfiguration>(Configuration);
            //services.AddTransient<APIBaseClassLibrary.V1.TokenAttribute.TokenValidator>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseSwagger();
 
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("../swagger/v1/swagger.json", "Inventories Api");
            });
            app.UseMvc(routes =>
            {
                // SwaggerGen won't find controllers that are routed via this technique.
                routes.MapRoute("default", "{controller=Home}/{action=Index}/{id?}");
            });
        }
    }
}
