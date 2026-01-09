using AtomUI.Desktop.Controls;
using Avalonia.Interactivity;
using BaseOnLine.Models;
using BaseOnLine.ViewModels;

namespace BaseOnLine.Views;

public partial class HistoryWindow : Window
{
    private readonly HistoryViewModel _viewModel;

    public HistoryWindow()
    {
        InitializeComponent();
    }

    public HistoryWindow(HistoryViewModel viewModel) : this()
    {
        _viewModel = viewModel;
        DataContext = viewModel;

        Loaded += async (s, e) => await viewModel.InitializeAsync();
    }

    private async void OnEditClicked(object? sender, RoutedEventArgs e)
    {
        if (sender is Avalonia.Controls.Button button &&
            button.Tag is HistoryRecord record)
        {
            var editVm = new EditHistoryViewModel(
                App.GetService<Services.ICalculationService>(),
                App.GetService<Services.IHistoryService>(),
                record
            );

            var editWindow = new EditHistoryWindow(editVm);

            // 等待编辑窗口关闭
            await editWindow.ShowDialog(this);

            // 如果保存成功，刷新列表
            if (editVm.DialogResult)
            {
                await _viewModel.RefreshCommand.ExecuteAsync(null);
            }
        }
    }
}
