using System.Windows;
using System.Windows.Controls;

namespace PFXT.Controls;

public enum CapsuleType { Primary, Success, Info, Warning, Danger, Unverified}

public partial class Capsules : UserControl
{
    public Capsules()
    {
        InitializeComponent();
    }
    
    public static readonly DependencyProperty StyleTypeProperty = DependencyProperty.Register(
        nameof(StyleType), typeof(CapsuleType), typeof(Capsules), new PropertyMetadata((CapsuleType.Unverified)));
    public CapsuleType StyleType
    {
        get => (CapsuleType)GetValue(StyleTypeProperty);
        set => SetValue(StyleTypeProperty,value);
    }

    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text), typeof(string), typeof(Capsules), new PropertyMetadata("unverified"));

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }
}