using Avalonia.Controls;
using Avalonia.Input;
using DisplayController.ViewModels;

namespace DisplayController.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
    }

    private void OnDisplayTapped(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is MainViewModel vm)
        {
            vm.ShowStatusBarTemporarilyCommand.Execute(null);
        }
    }
}
