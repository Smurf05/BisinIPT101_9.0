using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using Bisin.Framework.Data;
using Bisin.Framework.Interfaces;
using Bisin.Framework.Repositories;
using Bisin.WPF.ViewModels;

namespace Bisin.WPF
{
    public partial class App : Application
    {
        private IHost? _host;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            _host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    // Replace connection string to match your SQL Server
                    var conn = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=MotoDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";

                    services.AddDbContext<BisinDbContext>(opts =>
                        opts.UseSqlServer(conn));

                    services.AddScoped<IMotorcycleRepository, MotorcycleRepository>();

                    services.AddTransient<MainWindowViewModel>();
                    services.AddTransient<MotorcycleEditViewModel>();

                    services.AddSingleton<Views.MainWindow>();
                })
                .Build();

            // Ensure DB / apply migrations
            using (var scope = _host.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<BisinDbContext>();
                db.Database.Migrate();
            }

            var window = _host.Services.GetRequiredService<Views.MainWindow>();
            window.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _host?.Dispose();
            base.OnExit(e);
        }
    }
}
