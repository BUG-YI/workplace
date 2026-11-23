using System.Windows.Controls;
using PFXT.Models.SettingsM;
using PFXT.ViewModels.SettingVms;

namespace PFXT.Views.SettingView;

public partial class ConnectorConfiguration : Page
{
    public ConnectorConfiguration()
    {
        InitializeComponent();

        if (DataContext is ConnectorConfigurationVm vm)
        {
            vm.SelectConnDataCommand.Execute(null);
            Console.WriteLine("runed");
        }
    }
}