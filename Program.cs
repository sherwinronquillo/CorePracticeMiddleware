using Microsoft.Extensions.Configuration;

namespace CorePracticeMiddleware
{
    internal static class Program
    {
        public static IConfigurationRoot Configuration { get; private set; }

        [STAThread]
        static void Main()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddEnvironmentVariables()
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

            Configuration = builder.Build();

            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm(Configuration));
        }
    }
}