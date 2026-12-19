using System;
using System.IO;
using System.Windows.Forms;
using Autofac;
using Microsoft.Extensions.Configuration;
using Serilog;
using WinFormsApp1.Forms;
using WinFormsApp1.Infrastructure;
using PdfSharp.Fonts;

namespace WinFormsApp1
{
    internal static class Program
    {
        
        [STAThread]
        static void Main()
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            var configuration = builder.Build();

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .CreateLogger();

            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += new System.Threading.ThreadExceptionEventHandler(Application_ThreadException);
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var container = ContainerConfig.Configure();

            using (var scope = container.BeginLifetimeScope())
            {
                var mainForm = scope.Resolve<MainForm>();
                Application.Run(mainForm);
            }

            Log.CloseAndFlush();
        }

        private static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e) => ShowError(e.Exception);
        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e) => ShowError(e.ExceptionObject as Exception);

        private static void ShowError(Exception? ex)
        {
            Log.Error(ex, "Критическая ошибка приложения");
            MessageBox.Show($"Произошла непредвиденная ошибка:\n\n{ex?.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Log.CloseAndFlush();
            Application.Exit();
        }
    }
}