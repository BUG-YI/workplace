using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using PFXT.Db;
using PFXT.Models.SettingsM;

namespace PFXT.ViewModels.SettingVms;

public partial class ConnectorConfigurationVm:ObservableObject
{
    [ObservableProperty] private ObservableCollection<SettingM> _ipPool = [new SettingM()];
    public Dictionary<string, string> NavTop { get; set; } = new Dictionary<string, string>
    {
        {"连接名称","#bda1ff"},
        {"连接IP","#ffa3a3"},
        {"连接状态","#bfffa3"},
        {"连接测试/修改/删除","#a3e5ff"},
    };

    [RelayCommand]
    private async Task SelectConnData()
    {
        await using var conn = new SettingsConfigurationD();

        var list = await conn.SettingMs.ToListAsync();

        IpPool.Clear();
        foreach (var m in list)
        {
            IpPool.Add(m);
        }
    }

    [RelayCommand]
    private void AddIpAddr()
    {
        IpPool.Add(new SettingM{ IpAddr = "123", Name = "lis"});
    }
}