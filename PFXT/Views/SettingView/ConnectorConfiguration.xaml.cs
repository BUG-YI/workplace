using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using PFXT.Db;
using PFXT.Models.SettingsM;
using PFXT.Models.Tools;
using PFXT.ViewModels.SettingVms;

namespace PFXT.Views.SettingView;

public partial class ConnectorConfiguration : Page
{
    public ConnectorConfiguration()
    {
        InitializeComponent();

        try
        {
            using var createDb = new SettingsConfigurationD();
            createDb.Database.EnsureCreated();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }

        if (DataContext is ConnectorConfigurationVm vm)
        {
            vm.SelectConnDataCommand.Execute(null);
        }
    }
}