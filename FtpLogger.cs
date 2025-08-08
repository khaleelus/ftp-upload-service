using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace ftp_logger
{
    public static class FtpLogger
    {
        public static void ConfigureSerilog(IConfiguration _configuration)
        {
            Log.Logger = new LoggerConfiguration()
                    .Enrich.FromLogContext()
                    .ReadFrom.Configuration(_configuration)
                    .CreateLogger();
        }


        public static void AddSerilogLogging(this IServiceCollection services, IConfiguration configuration)
        {
            ConfigureSerilog(configuration);
            services.AddLogging(loggingBuilder =>
                loggingBuilder.AddSerilog(dispose: true));
        }
    }
}
