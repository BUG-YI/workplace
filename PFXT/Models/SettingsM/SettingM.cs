using System.ComponentModel.DataAnnotations;

namespace PFXT.Models.SettingsM;

    public class SettingM
    {
        public int Id { get; set; }
        [MaxLength(36)] public string? Uuid { get; set; } = Guid.NewGuid().ToString("N");
        [MaxLength(40)]
        public string? Name { get; set; }
        [MaxLength(16)]
        public string? IpAddr { get; set; }
    }