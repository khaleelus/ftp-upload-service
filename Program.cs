using ftp_data_library.Contexts;
using ftp_logger;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.EntityFrameworkCore;
using Serilog;
using wcs_ftp_reader_service.Models.dto;
using wcs_ftp_reader_service.Services;
using wcs_ftp_reader_service.LogManager;
using ftp_logger.dto;
using NATS.Client.Core;
using wcs_ftp_reader_service.Nats.Publisher;
using Microsoft.AspNetCore.HttpsPolicy;


try
{
    var builder = Host.CreateApplicationBuilder(args);

    var services = builder.Services;

    var configurationBuilder = new ConfigurationBuilder()
                 .SetBasePath(AppContext.BaseDirectory)
                 .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

    var configuration = configurationBuilder.Build();

    services.AddSingleton(configuration);

    services.AddSerilog();
    services.AddSerilogLogging(configuration);

    services.AddSingleton<CentralLogManager>(sp =>
    {
        return new CentralLogManager(Log.Logger);  
    });

   
    services.AddSingleton<LogQueue>();
    services.AddSingleton<TansactionLogQueue>();

    services.AddDbContextFactory<WmsDbContext>(options =>
    {
        options.UseSqlServer(configuration.GetConnectionString("Wms_Db"));
    });

    //2025-04-23 | added
    builder.Services.AddSingleton<NatsConnection>();

    builder.Services.AddSingleton<IMessageRouter>(provider =>
    {
        var logger = provider.GetRequiredService<ILogger<MessageRouter>>();
        var natsConnection = provider.GetRequiredService<NatsConnection>();
        return new MessageRouter(logger, natsConnection);
    });
    // end

    services.Configure<FtpSettings>(configuration.GetSection("FtpSettings"));
    services.Configure<FtpFolderConfig>(configuration.GetSection("FtpFolderSettings"));
    services.Configure<HaiMapperConfig>(configuration.GetSection("HAI_URLS"));
    services.Configure<ServiceConfiguration>(configuration.GetSection("ServiceConfiguration"));

    services.AddHostedService<LogProcessingService>();
    services.AddHostedService<Pick_FtpFileMonitorService>();
    services.AddHostedService<SkuSync_FtpFileMonitorService>();
    services.AddHostedService<Putaway_FtpFileMonitorService>();

    services.AddHostedService<Purge_FtpFileMonitorService>();
    services.AddHostedService<Cyco_FtpFileMonitorService>();
    services.AddHostedService<CancelOrder_FtpFileMonitorService>();

    // Add the Windows Service
    services.AddWindowsService();

    var host = builder.Build();

    // Set up event subscription
     

    host.Run();

}
catch (Exception e)
{
    Log.Error(e, "An error occurred while starting the service.");
}

 