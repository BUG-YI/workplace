using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using PFXT.Controls;
using PFXT.Db;
using PFXT.Models.ProjectAndTask;
using PFXT.Models.Tools;

namespace PFXT.ViewModels.TaskVms;

public partial class TaskVm:ObservableObject
{
    // [ObservableProperty] private CapsuleM _capsuleM = new CapsuleM { Info = "danger",Type = CapsuleType.Danger};

    // [ObservableProperty] private TaskM _changeState = new TaskM { Cm = new CapsuleM(){Info = "danger", Type = CapsuleType.Danger}}; 

    private string _uuid = "";
    
    [ObservableProperty] private string? _project = "";
    [ObservableProperty]private CapsuleM _capsuleM = new CapsuleM();
    [ObservableProperty]private Visibility _taskProgress = Visibility.Collapsed;
    [ObservableProperty] private ObservableCollection<NewTaskItemsVm> _taskMs = [];

    public TaskVm()
    {
        
    }
    
    [RelayCommand]
    private async Task LoadData((string? u,string? n)? o)
    {
        if (o is not null)
        {
            var(u, n) = o.Value;
            if (_uuid.Equals(u))
            {
                return;
            }

            Console.WriteLine(n);
            await using var db = new DbConfiguration();
            Project = n;
            _uuid = u!;
            var list = await db.TasksMs.Where(p => u!.Equals(p.ProjectUuid)).ToListAsync();
            TaskMs.Clear();
            foreach (var d in list)
            {
                TaskMs.Add(new NewTaskItemsVm(d));
            }
        }
    }
}