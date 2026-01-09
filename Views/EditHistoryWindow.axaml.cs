using AtomUI.Desktop.Controls;
using Avalonia.Interactivity;
using BaseOnLine.ViewModels;

namespace BaseOnLine.Views;

public partial class EditHistoryWindow : Window
{
    private readonly EditHistoryViewModel _viewModel;

    public EditHistoryWindow()
    {
        InitializeComponent();
    }

    public EditHistoryWindow(EditHistoryViewModel viewModel) : this()
    {
        _viewModel = viewModel;
        DataContext = viewModel;
    }

    private async void OnSaveClicked(object? sender, RoutedEventArgs e)
    {
        // 执行保存命令
        await _viewModel.SaveCommand.ExecuteAsync(null);

        // 如果保存成功，关闭窗口
        if (_viewModel.DialogResult)
        {
            Close();
        }
    }

    private void OnCancelClicked(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
