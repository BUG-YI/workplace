using System.Drawing.Printing;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using PFXT.Controls;
using PFXT.Db;
using PFXT.Models.ProjectAndTask;
using PFXT.Models.Tools;

namespace PFXT.ViewModels.TaskVms;

public partial class NewTaskItemsVm(TasksM model) : ObservableObject
{
    public TasksM? TasksM { get; set; } = model;
    [ObservableProperty]private CapsuleM _capsuleM = new CapsuleM{Info = "unverified", Type = CapsuleType.Unverified};
    [ObservableProperty] private Visibility _visibility = Visibility.Collapsed;
    [ObservableProperty] private string _taskState = "gray";

    private void _taskStates(int a)
    {
        if (a ==0)
        {
            CapsuleM = new CapsuleM { Info = "error", Type = CapsuleType.Danger };
            TaskState = "red";
        }
        else if (a == 1)
        {
            CapsuleM = new CapsuleM { Info = "success", Type = CapsuleType.Success };
            TaskState = "green";
        }        
        else if (a == 8)
        {
            CapsuleM = new CapsuleM { Info = "warning", Type = CapsuleType.Warning };
            TaskState = "#ffbb00";
        }
    }
    
    [RelayCommand]
    private async Task VerityTask(object o)
    {
        Console.WriteLine(o);

        // await using var db =new DbConfiguration();
        //
        // var data =await db.TasksMs.Where(d => o.Equals(d.Uuid)).FirstOrDefaultAsync();

        _taskStates(8);
        
    }
}