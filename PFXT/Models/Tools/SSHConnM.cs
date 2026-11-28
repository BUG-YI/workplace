using System.ComponentModel.DataAnnotations;

namespace PFXT.Models.Tools;

public class SSHConnM
{
    public int Id { get; set; }
    [MaxLength(32)] public string Name { get; set; } = "新建连接";
    [MaxLength(16)]public required string Host { get; set; }
    [MaxLength(6)] public int Port { get; set; } = 22;
    [MaxLength(120)]public required string Username { get; set; }
    [MaxLength(120)]public required string Passwd { get; set; }
    [MaxLength(10)] public string Protocol { get; set; } = "Tcp";
    [MaxLength(40)] public string Uuid { get; set; } = Guid.NewGuid().ToString("N");
    public DateTime CreateTime { get; set; } = DateTime.Now;
    public DateTime? ChangeTime { get; set; } 
}