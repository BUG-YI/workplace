using System.Configuration;
using System.Data;
using System.Windows;
using PFXT.Db;

namespace PFXT;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        AppDomain.CurrentDomain.UnhandledException += (s, args) =>
        {
            MessageBox.Show($"出错：{args.ExceptionObject}");
        };

        DispatcherUnhandledException += (s, args) =>
        {
            MessageBox.Show($"ui出错：{args.Exception}");
            args.Handled = true;
        };
        
        base.OnStartup(e);
        // using (var db = new DbConfiguration())
        // {
        //     db.Database.EnsureCreated();
        // }
        //
        // using (var sdb = new SettingsConfigurationD())
        // {
        //     sdb.Database.EnsureCreated();
        // }
    }
}