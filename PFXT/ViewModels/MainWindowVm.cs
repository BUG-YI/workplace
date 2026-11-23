using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PFXT.Db;
using PFXT.Models.ProjectAndTask;
using PFXT.ViewModels.TaskVms;

namespace PFXT.ViewModels;

public partial class MainWindowVm:ObservableObject
{
    public TaskVm TaskVm { get; }=new TaskVm();
    [ObservableProperty] private ObservableCollection<ProjectsM> _sidebar = [];

    [RelayCommand]
    private async Task SelectData()
    {
        await using var db = new DbConfiguration();

        var list = db.ProjectsMs.ToList();
        foreach (var v in list)
        {
            await Task.Delay(50);
            Sidebar.Add(v);
        }
    }   
}