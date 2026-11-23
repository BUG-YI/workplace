using CommunityToolkit.Mvvm.ComponentModel;

namespace PFXT.ViewModels.Base;

public partial class BaseItemVm<TModel>:ObservableObject where TModel:class
{
    public TModel Model { get; }

    protected BaseItemVm(TModel model)
    {
        Model = model ?? throw new ArgumentNullException(nameof(model));
    }

    public void RaiseAllPropertyChanged()
    {
        OnPropertyChanged();
    }
}