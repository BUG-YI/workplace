using System.ComponentModel.DataAnnotations;
using System.Net.Mime;

namespace PFXT.Models.ProjectAndTask;

public class ProjectsM
{
    public int Id { get; set; }
    
    [MaxLength(255)]
    public string? Name { get; set; }

    [MaxLength(40)] public string? Uuid { get; set; }
}