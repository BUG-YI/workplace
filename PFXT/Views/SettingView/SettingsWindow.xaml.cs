using System.Windows;
using System.Windows.Controls;
using PFXT.ViewModels.SettingVms;

namespace PFXT.Views.SettingView;

public partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();

        SettingPageShow.Navigate(new ConnectorConfiguration());
    }

    private void ShowSettingPage(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn)
        {
            Console.WriteLine(btn.Tag);
            if ("1".Equals(btn.Tag))
            {
                
            }
        }
        SettingPageShow.Navigate(new ConnectorConfiguration());
    }
}