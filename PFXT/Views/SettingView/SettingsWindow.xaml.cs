using System.Windows;
using System.Windows.Controls;

namespace PFXT.Views.SettingView;

public partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();
    }

    private void ShowSettingPage(object sender, RoutedEventArgs e)
    {
        SettingPageShow.Navigate(new ConnectorConfiguration());
    }
}