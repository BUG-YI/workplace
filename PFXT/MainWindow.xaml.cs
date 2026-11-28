using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using PFXT.Models.ProjectAndTask;
using PFXT.ViewModels;
using PFXT.ViewModels.TaskVms;
using PFXT.Views.SettingView;
using PFXT.Views.TaskView;

namespace PFXT;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        // MainContent.Navigate(new TaskDetailPage());
        
        if (DataContext is MainWindowVm vm)
        {
            vm.SelectDataCommand.Execute(null);
        }
    }

    private void CloseMainWindow(object sender, MouseButtonEventArgs e)
    {
        this.Close();
    }

    private void MoveWindow(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed)
        {
            this.DragMove();
        }
    }

    private void MinWindow(object sender, MouseButtonEventArgs e)
    {
        this.WindowState = WindowState.Minimized;
    }

    private void ClickExpend(object sender, MouseButtonEventArgs e)
    {
        if (sender is Border clickBorder)
        {
            if (clickBorder.Parent is Grid parentGrid)
            {
                foreach (UIElement c in parentGrid.Children)
                {
                    if (c is Border { Name: "ShowBorder" })
                    {
                        c.Visibility = c.Visibility == Visibility.Collapsed ? Visibility.Visible : Visibility.Collapsed;
                    }
                }
            }
        }
    }

    private async void FlushProjectList(object sender, MouseButtonEventArgs e)
    {
        try
        {
            if (DataContext is MainWindowVm vm)
            {
                vm.Sidebar = [];

                await Task.Delay(2000);
                vm.SelectDataCommand.Execute(null);
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception.Message);
        }
        
    }

    private void ShowTasksInfo(object sender, MouseButtonEventArgs e)
    {
        if (sender is TextBlock tb)
        {
            if (tb.DataContext is ProjectsM m)
            {
                if (DataContext is MainWindowVm vm)
                {
                    StartInfo.Visibility = Visibility.Collapsed;
                    vm.TaskVm.LoadDataCommand.Execute((m.Uuid,m.Name));
                    MainContent.Navigate(new TaskDetailPage
                    {
                        DataContext = vm.TaskVm
                    });
                    MainContent.Visibility = Visibility.Visible;
                }
            }
        }
    }

    private void ShowSettingW(object sender, RoutedEventArgs e)
    {

        var w = new SettingsWindow();
        w.Show();
    }
}