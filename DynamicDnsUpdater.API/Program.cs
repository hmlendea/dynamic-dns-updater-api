using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

namespace DynamicDnsUpdater.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(static webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}
