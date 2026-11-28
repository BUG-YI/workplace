using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PFXT.ViewModels.SettingVms;

public partial class SettingsVm:ObservableObject
{
    private int _currentPage= 0; 
    [ObservableProperty] private Visibility _page1 = Visibility.Visible;
    [ObservableProperty] private Visibility _page2 = Visibility.Collapsed;
    [ObservableProperty] private Visibility _page3 = Visibility.Collapsed; 
    public Dictionary<object, List<string>> NavList { get; } = new Dictionary<object, List<string>>
    {
        { 0, ["连接主机或虚拟机", "/Assets/Image/other/connector.png"] },
        { 1, ["设置", "/Assets/Image/other/setting.png"]},
        { 2, ["日志", "/Assets/Image/other/log.png"]}
    };

    [RelayCommand]
    private void ChangePage(int n)
    {
        if (n==_currentPage)return;
        _currentPage = n;
        Page1 = Visibility.Collapsed;
        Page2 = Visibility.Collapsed;
        Page3 = Visibility.Collapsed;

        switch (n)
        {
            case 0:Page1 = Visibility.Visible;break;
            case 1:Page2 = Visibility.Visible;break;
            case 2:Page3 = Visibility.Visible;break;
        }
    }
}