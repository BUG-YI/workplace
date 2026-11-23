
using System.IO;
using Microsoft.EntityFrameworkCore;
using PFXT.Models.SettingsM;

namespace PFXT.Db;

public class SettingsConfigurationD:DbContext
{
    public DbSet<SettingM> SettingMs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"PFXT","Db");
        Directory.CreateDirectory(folder);
        string dbPath = Path.Combine(folder, "SettingDb.db");
        
        string conn = $"Data Source={dbPath}";

        optionsBuilder.UseSqlite(conn);
    }
}