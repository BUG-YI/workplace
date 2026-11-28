using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using PFXT.Db;
using PFXT.Models.SettingsM;
using PFXT.Models.Tools;
using PFXT.Tools;

namespace PFXT.ViewModels.SettingVms;

public partial class ConnectorConfigurationVm:ObservableObject
{

    private SSHConn _sshConn;
    private bool _isChange = true;
    private SSHConnM _oldConnM = new SSHConnM{ Host = "", Passwd = "", Username = "", Port = 22, Protocol = "Tcp"};
    [ObservableProperty] private Visibility _showAddControl = Visibility.Collapsed;
    [ObservableProperty] private SSHConnM _connData = new SSHConnM{ Host = "", Passwd = "", Username = "", Port = 22, Protocol = "Tcp"};
    [ObservableProperty] private ObservableCollection<SSHConnM> _ipPool = [new SSHConnM{ Name = "Windows 2019", Host = "1.1.1.1", Passwd = "12345", Username = "zhangs"}];
    
    public Dictionary<string, string> NavTop { get; set; } = new Dictionary<string, string>
    {
        {"连接名称","#bda1ff"},
        {"连接IP","#ffa3a3"},
        {"连接协议/端口","#a3e5ff"},
        {"连接状态","#bfffa3"},
        {"连接测试/修改/删除","#a3e5ff"},
    };

    [RelayCommand]
    private async Task SelectConnData()
    {
        await using var conn = new SettingsConfigurationD();

        var list = await conn.ConnectionPool.ToListAsync();

        IpPool.Clear();
        foreach (var m in list)
        {
            IpPool.Add(m);
        }
    }

    [RelayCommand]
    private void AddConn()
    {
        ShowAddControl = Visibility.Visible;
        _isChange = false;
        // IpPool.Add(new SSHConnM{ Name = "Windows 2019", Host = "1.1.1.1", Passwd = "12345", Username = "zhangs"});
    }

    [RelayCommand]
    private void CancelConn()
    {
        ShowAddControl = Visibility.Collapsed;
    } 
    [RelayCommand]
    private async Task SaveConn(SSHConnM? model)
    {
        ShowAddControl = Visibility.Collapsed;
        
        if (!ConnData.Host.Equals("") && !ConnData.Username.Equals("") && !ConnData.Passwd.Equals(""))
        {
            SSHConnM d = new SSHConnM
            {
                Name = ConnData.Name,
                Host = ConnData.Host,
                Username = ConnData.Username,
                Passwd = ConnData.Passwd,
                Protocol = ConnData.Protocol,
                Port = ConnData.Port
            };
            
            if (!Regex.IsMatch(d.Host,@"^(?:(?:25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)\.){3}(?:25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)$"))
            {
                MessageBox.Show($"{d.Host}格式不对");
                return;
            }

            if (_isChange)
            {
                Console.WriteLine(_oldConnM.Username);
                Console.WriteLine(d.Username);
                if (d.Host.Equals(_oldConnM.Host)&&d.Passwd.Equals(_oldConnM.Passwd)&&d.Port.Equals(_oldConnM.Port)&&d.Protocol.Equals(_oldConnM.Protocol)&&d.Username.Equals(_oldConnM.Username))
                {
                    Console.WriteLine("未更改");
                    return;
                }

                try
                {
                    await using var db = new SettingsConfigurationD();
                    db.ConnectionPool.Update(d);
                    Console.WriteLine("update successfully");
                }
                catch (Exception e)
                {
                    Console.WriteLine("update failed");
                    Console.WriteLine(e);
                }
            }
            else
            {
                if (IpPool.Any(m => m.Host.Equals(d.Host)))
                {
                    MessageBox.Show("已有相同连接");
                    return;
                }

                try
                {
                    await using var sc = new SettingsConfigurationD();
                    sc.ConnectionPool.Add(d);
                    await sc.SaveChangesAsync();
                    IpPool.Add(d);
                    Console.WriteLine("Add connection successfully");
                }
                catch (Exception e)
                {
                    Console.WriteLine("add failed");
                    Console.WriteLine(e);
                }
            }
        }
        
    }   
    
    [RelayCommand]
    private async Task TestConn(SSHConnM? o)
    {
        bool b;
        SSHConn sshConnCli = new SSHConn();
        var (host,port,name,passwd) = o is null ? (ConnData.Host, ConnData.Port, ConnData.Username, ConnData.Passwd) : 
            (o.Host, o.Port, o.Username, o.Passwd);
        // Console.WriteLine(host,port,name,passwd);
        b =await Task.Run(()=>sshConnCli.StartSshConn(host, port, name, passwd));
        Console.WriteLine(b ? "connection successfully!" : "connection failed!");
    }

    [RelayCommand]
    private async Task ChangeConn(SSHConnM m)
    {
        ShowAddControl = Visibility.Visible;
        _isChange = true;
        _oldConnM = new SSHConnM
        {
            Name = m.Name,
            Host = m.Host,
            Port = m.Port,
            Username = m.Username,
            Passwd = m.Passwd,
            Protocol = m.Protocol
        };
        ConnData = m;
        
        Console.WriteLine($"{m.Host},{m.Port},{m.Username},{m.Passwd}");
    }
    
    [RelayCommand]
    private async Task DelConn(SSHConnM m)
    {
        try
        {
            await using var db = new SettingsConfigurationD();
            db.ConnectionPool.Remove(m);
            await db.SaveChangesAsync();
            IpPool.Remove(m);
            Console.WriteLine("del successfully");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    [RelayCommand]
    private void RunCommand()
    {
        SSHConn sshConn = new SSHConn();
        sshConn.StartSshConn(ConnData.Host, ConnData.Port, ConnData.Username, ConnData.Passwd);
        var d = sshConn.Exec("ls -l");
        Console.WriteLine($"ok:{d.Ok}");
        Console.WriteLine($"exitcode:{d.ExitCode}");
        Console.WriteLine($"error:{d.Error}");
        Console.WriteLine($"output:{d.Output}");
    }
    
    
}