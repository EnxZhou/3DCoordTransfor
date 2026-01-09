using BaseOnLine.Models;
using BaseOnLine.Services;

namespace BaseOnLine.ViewModels;

using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using BaseOnLine.Models;
using BaseOnLine.Services;

public partial class HistoryViewModel : ViewModelBase
{
    private readonly IHistoryService _historyService;

    [ObservableProperty]
    private ObservableCollection<HistoryRecord> _historyRecords = new();

    [ObservableProperty]
    private HistoryRecord? _selectedRecord;

    [ObservableProperty]
    private string _searchKeyword = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private int _totalCount;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(PreviousPageCommand))]
    [NotifyCanExecuteChangedFor(nameof(NextPageCommand))]
    private int _pageCount;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(PreviousPageCommand))]
    [NotifyCanExecuteChangedFor(nameof(NextPageCommand))]
    private int _currentPage = 1;

    private const int PageSize = 20;

    public HistoryViewModel(IHistoryService historyService)
    {
        _historyService = historyService;
    }

    /// <summary>
    /// 初始化并加载数据
    /// </summary>
    public async Task InitializeAsync()
    {
        await LoadHistoryAsync();
    }

    /// <summary>
    /// 加载历史记录
    /// </summary>
    [RelayCommand]
    private async Task LoadHistoryAsync()
    {
        IsLoading = true;

        try
        {
            var offset = (CurrentPage - 1) * PageSize;
            var records = await _historyService.GetAllHistoryAsync(offset, PageSize);

            HistoryRecords.Clear();
            foreach (var record in records)
            {
                HistoryRecords.Add(record);
            }

            TotalCount = await _historyService.GetHistoryCountAsync();
            PageCount = TotalCount/PageSize + (TotalCount%PageSize > 0 ? 1 : 0);
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// 搜索历史记录
    /// </summary>
    [RelayCommand]
    private async Task SearchAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchKeyword))
        {
            await LoadHistoryAsync();
            return;
        }

        IsLoading = true;

        try
        {
            var records = await _historyService.SearchHistoryAsync(SearchKeyword);

            HistoryRecords.Clear();
            foreach (var record in records)
            {
                HistoryRecords.Add(record);
            }

            TotalCount = records.Count;
            PageCount = TotalCount/PageSize + (TotalCount%PageSize > 0 ? 1 : 0);
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// 删除历史记录
    /// </summary>
    [RelayCommand]
    private async Task DeleteRecordAsync(HistoryRecord? record)
    {
        if (record == null) return;

        var success = await _historyService.DeleteHistoryAsync(record.Id);

        if (success)
        {
            HistoryRecords.Remove(record);
            TotalCount--;
        }
    }

    /// <summary>
    /// 加载到主界面（将历史数据回填到计算界面）
    /// </summary>
    [RelayCommand]
    private void LoadToMain(HistoryRecord? record)
    {
        if (record == null) return;

        // 通过消息机制通知MainViewModel加载数据
        WeakReferenceMessenger.Default.Send(new LoadHistoryRecordMessage(record));
    }

    /// <summary>
    /// 上一页
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanGoPreviousPage))]
    private async Task PreviousPageAsync()
    {
        CurrentPage--;
        await LoadHistoryAsync();
    }

    private bool CanGoPreviousPage() => CurrentPage > 1;

    /// <summary>
    /// 下一页
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanGoNextPage))]
    private async Task NextPageAsync()
    {
        CurrentPage++;
        await LoadHistoryAsync();
    }

    private bool CanGoNextPage() => CurrentPage < PageCount;

    /// <summary>
    /// 刷新数据
    /// </summary>
    [RelayCommand]
    private async Task RefreshAsync()
    {
        CurrentPage = 1;
        SearchKeyword = string.Empty;
        await LoadHistoryAsync();
    }
}
