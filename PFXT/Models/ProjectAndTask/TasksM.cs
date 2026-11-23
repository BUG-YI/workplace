using System.ComponentModel.DataAnnotations;

namespace PFXT.Models.ProjectAndTask;

public enum TaskStates { Success=1, Error=0, Warning=8, Unverified=5}

public class TasksM
{
    public int Id { get; init; }

    [MaxLength(40)] public string? ProjectUuid { get; init; }

    [MaxLength(255)] public string? Name { get; init; }

    [MaxLength(10)] public string? Count { get; init; }
    
    [MaxLength(20)]public string? Path { get; init; }
    
    [MaxLength(300)]public string? Args { get; init; }
    
    [MaxLength(3)] public string? Score { get; init; }
    [MaxLength(40)]public string? Uuid { get; init; }

    public int State { get; set; } = (int)TaskStates.Unverified;
}