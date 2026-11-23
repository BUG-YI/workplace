using System.IO;
using Microsoft.EntityFrameworkCore;
using PFXT.Models.ProjectAndTask;

namespace PFXT.Db;

public class DbConfiguration:DbContext
{
    public DbSet<ProjectsM> ProjectsMs { get; set; }
    public DbSet<TasksM> TasksMs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"PFXT","Db");
        Directory.CreateDirectory(folder);
        string dbPath = Path.Combine(folder, "data.db");
        
        string conn = $"Data Source={dbPath}";
        optionsBuilder.UseSqlite(conn);
    }
}