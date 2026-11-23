using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using PFXT.Controls;
using PFXT.ViewModels.TaskVms;

namespace PFXT.Views.TaskView;

public partial class TaskDetailPage : Page
{
    public TaskDetailPage()
    {
        InitializeComponent();
    }

    private void ExpendOrHidden(object sender, MouseButtonEventArgs e)
    {
        if (sender is Border bor)
        {
            if (bor.Child is TextBlock tb)
            {
                tb.Text = "收起".Equals(tb.Text)? "展开": "收起";
            }
            
            if (bor.Parent is Grid grid)
            {
                foreach (UIElement c in grid.Children)
                {
                    if (c is Border b && "contents".Equals(b.Tag))
                    {
                        if (b.Child is TextBlock t)
                        {
                            t.TextWrapping = t.TextWrapping == TextWrapping.Wrap? TextWrapping.NoWrap:TextWrapping.Wrap;
                            t.Height = t.TextWrapping == TextWrapping.Wrap? 300:double.NaN;
                            t.TextTrimming = t.TextTrimming == TextTrimming.CharacterEllipsis? TextTrimming.None:TextTrimming.CharacterEllipsis;
                        }
                    }
                }
            }
        }
    }

    private void TestData(object sender, RoutedEventArgs e)
    {
        if (DataContext is TaskVm vm)
        {
            vm.LoadDataCommand.Execute(null);
        }
    }
}