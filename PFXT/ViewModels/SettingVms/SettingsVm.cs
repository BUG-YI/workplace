using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace PFXT.ViewModels.SettingVms;

public class SettingsVm:ObservableObject
{
    public Dictionary<object, object> NavList { get; } = new Dictionary<object, object>
    {
        {"连接主机或虚拟机","/Assets/Image/other/connector.png"},
        {"设置","/Assets/Image/other/setting.png"},
        {"日志","/Assets/Image/other/log.png"}
    };
}