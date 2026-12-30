using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Signio.API.Documentacion;
using Signio.API.Handlers;
using Signio.API.Models;
using Signio.Models;
using Signio.Models.Gupshup;
using Signio.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace Signio.API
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
            services.Configure<ConnectionStrings>(opts => Configuration.GetSection("ConnectionStrings").Bind(opts));
            services.Configure<SecuritySettings>(opts => Configuration.GetSection("SecuritySettings").Bind(opts));
            services.Configure<GupshupSettings>(opts => Configuration.GetSection("Gupshup").Bind(opts));
            services.Configure<SeguridadSettings>(opts => Configuration.GetSection("Seguridad").Bind(opts));
            services.AddAuthentication("BasicAuthentication").AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>("BasicAuthentication", null);
            services.AddTransient<ICreacionData, CreacionData>();

            // Integracion WhatsApp / Gupshup
            services.AddTransient<IWhatsappTemplateData, WhatsappTemplateData>();
            services.AddTransient<IGupshupService, GupshupService>();

            // Configuracion de Gupshup por compania desde Seguridad.API: singleton
            // porque guarda la copia en memoria; se precarga al arrancar.
            services.AddSingleton<ISeguridadConfigService, SeguridadConfigService>();
            services.AddHostedService<PrecargaConfigGupshup>();

            
            // Documentacion: pagina en /docs y contrato en /swagger/v1/swagger.json. Ver Documentacion/README.md
            services.AddDocumentacion();

            services.AddControllers();
            services.AddCors(c =>
            {
                c.AddPolicy("AllowOrigin", options => options.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseDocumentacion();

            app.UseHttpsRedirection();

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapDocumentacion();
            });
        }
    }
}
