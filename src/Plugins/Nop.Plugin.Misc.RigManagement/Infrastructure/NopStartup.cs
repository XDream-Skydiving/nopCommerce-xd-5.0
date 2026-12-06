using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Plugin.Misc.RigManagement.Factories;
using Nop.Plugin.Misc.RigManagement.Models.Xero;
using Nop.Plugin.Misc.RigManagement.Services;
using Xero.NetStandard.OAuth2.Api;
using Xero.NetStandard.OAuth2.Client;
using Xero.NetStandard.OAuth2.Config;

namespace Nop.Plugin.Misc.RigManagement.Infrastructure
{
    /// <summary>
    /// Represents object for the configuring services on application startup
    /// </summary>
    public class NopStartup : INopStartup
    {
        //public NopStartup(IConfiguration configuration)
        //{
        //    Configuration = configuration;
        //}

        public IConfiguration Configuration { get; }

        /// <summary>
        /// Add and configure any of the middleware
        /// </summary>
        /// <param name="services">Collection of service descriptors</param>
        /// <param name="configuration">Configuration of the application</param>
        public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IRigManagementService, RigManagementService>();
            services.AddScoped<IRigManagementReportModelFactory, RigManagementReportModelFactory>();
            services.AddScoped<IWisePaymentService, WisePaymentService>();
            //services.AddScoped<IXeroAPIService, XeroAPIService>(); // Register IXeroAPIService
            services.AddHttpClient<XeroClient>();
            services.AddScoped<ITokenIO, NOPStorageTokenIO>();
            services.AddScoped<IXeroRentalSyncService, XeroRentalSyncService>();
            services.AddScoped<IAccountingApi, AccountingApi>();

            services.Configure<XeroConfiguration>(configuration.GetSection("XeroConfiguration"));

        }

        /// <summary>
        /// Configure the using of added middleware
        /// </summary>
        /// <param name="application">Builder for configuring an application's request pipeline</param>
        public void Configure(IApplicationBuilder application)
        {
        }

        /// <summary>
        /// Gets order of this startup configuration implementation
        /// </summary>
        public int Order => 2222;
    }
}