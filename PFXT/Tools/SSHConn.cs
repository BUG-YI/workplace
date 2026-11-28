using Renci.SshNet;

namespace PFXT.Tools;

public class SSHConn:IDisposable
{
    private SshClient? _sshClient;
    private bool IsConnected => _sshClient?.IsConnected == true;
    
    /// <summary>
    /// 使用账户名和密码连接
    /// 返回bool值
    /// </summary>
    /// <param name="host">IP</param>
    /// <param name="port">端口</param>
    /// <param name="user">账户名</param>
    /// <param name="passwd">密码</param>
    /// <returns>bool</returns>
    public bool StartSshConn(string host, int port, string user, string passwd)
    {
        try
        {
            _sshClient = new SshClient(host.Trim(), port, user.Trim(), passwd.Trim());
            _sshClient.Connect();
            Console.WriteLine(_sshClient.IsConnected ? $"{host}: connection successfully!" : $"{host}: connection failed!");
            return true;
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

        return false;
    }

    public (bool Ok, string Output, string Error, int? ExitCode) Exec(string command)
    {
        if (_sshClient is null || !_sshClient.IsConnected) return (false, "", "failed", -1);

        using var cmd = _sshClient.CreateCommand(command);
        cmd.Execute();
        
        return (cmd.ExitStatus ==0, cmd.Result, cmd.Error, cmd.ExitStatus);
    }

    private void CloseConn()
    {
        _sshClient?.Disconnect();
        _sshClient?.Dispose();
        _sshClient = null;
    }

    public void Dispose() => CloseConn();
}