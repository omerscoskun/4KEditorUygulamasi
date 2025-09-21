using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using EditorDesk.App.Forms;
using EditorDesk.Application.Interfaces;
using EditorDesk.Application.Services;
using EditorDesk.Domain.Abstractions;
using EditorDesk.Infrastructure.Config;
using EditorDesk.Infrastructure.Excel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EditorDesk.App
{
    public static class AppStartup
    {
        public static IHost BuildHost()
        {
            return Host.CreateDefaultBuilder()
                .ConfigureServices(svcs =>
                {
                    svcs.AddSingleton<LocalSettingsManager>();
                    svcs.AddSingleton<ISubmissionRepository, ClosedXmlSubmissionRepository>();
                    svcs.AddScoped<ISubmissionService, SubmissionService>();

                    svcs.AddTransient<DecisionDialog>();
                    svcs.AddTransient<ApplicationForm>();
                    svcs.AddTransient<SettingsForm>();

                    svcs.AddTransient<MainForm>();
                    svcs.AddTransient<ApplicationForm>();
                    svcs.AddTransient<SettingsForm>();
                })
                .Build();
        }
    }

}
