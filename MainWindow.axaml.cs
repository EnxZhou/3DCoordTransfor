using AtomUI.Desktop.Controls;
using Avalonia.Interactivity;
using BaseOnLine.ViewModels;
using BaseOnLine.Views;

namespace BaseOnLine;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    public MainWindow(MainViewModel viewModel) : this()
    {
        DataContext = viewModel;
    }

    private void OnOpenHistoryClicked(object? sender, RoutedEventArgs e)
    {
        var historyVm = App.GetService<HistoryViewModel>();
        var historyWindow = new HistoryWindow(historyVm);
        historyWindow.Show();
    }
}