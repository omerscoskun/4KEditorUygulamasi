using EditorDesk.App;
using EditorDesk.App.Forms;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows.Forms;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        using (var login = new LoginForm())
        {
            if (login.ShowDialog() != DialogResult.OK)
                return;
        }

        var host = AppStartup.BuildHost();
        using var scope = host.Services.CreateScope();
        var main = scope.ServiceProvider.GetRequiredService<MainForm>();
        Application.Run(main);
    }
}
