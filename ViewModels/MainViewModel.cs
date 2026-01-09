using BaseOnLine.Models;
using BaseOnLine.Services;

namespace BaseOnLine.ViewModels;

using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using BaseOnLine.Models;
using BaseOnLine.Services;

public partial class MainViewModel : ViewModelBase
{
    private readonly ICalculationService _calculationService;
    private readonly IHistoryService _historyService;

    // 原坐标系 - 点1
    [ObservableProperty]
    private double _sourceP1X = 0.0;

    [ObservableProperty]
    private double _sourceP1Y = 0.0;

    [ObservableProperty]
    private double _sourceP1Z = 0.0;

    // 原坐标系 - 点2
    [ObservableProperty]
    private double _sourceP2X = 100.0;

    [ObservableProperty]
    private double _sourceP2Y = 0.0;

    [ObservableProperty]
    private double _sourceP2Z = 0.0;

    // 目标坐标系 - 点1
    [ObservableProperty]
    private double _targetP1X = 10.0;

    [ObservableProperty]
    private double _targetP1Y = 10.0;

    [ObservableProperty]
    private double _targetP1Z = 0.0;

    // 目标坐标系 - 点2
    [ObservableProperty]
    private double _targetP2X = 10.0;

    [ObservableProperty]
    private double _targetP2Y = 110.0;

    [ObservableProperty]
    private double _targetP2Z = 0.0;

    // 计算结果显示
    [ObservableProperty]
    private string _translationX = "0.000";

    [ObservableProperty]
    private string _translationY = "0.000";

    [ObservableProperty]
    private string _translationZ = "0.000";

    [ObservableProperty]
    private string _rotationX = "0.000°";

    [ObservableProperty]
    private string _rotationY = "0.000°";

    [ObservableProperty]
    private string _rotationZ = "0.000°";

    // 保存相关
    [ObservableProperty]
    private string? _calculationName;

    [ObservableProperty]
    private string? _description;

    [ObservableProperty]
    private bool _isSaving;

    // 最近的计算结果
    private CalculationResult? _lastResult;

    public MainViewModel(ICalculationService calculationService, IHistoryService historyService)
    {
        _calculationService = calculationService;
        _historyService = historyService;

        // 注册消息接收器，用于从历史记录加载数据
        WeakReferenceMessenger.Default.Register<LoadHistoryRecordMessage>(this, (r, m) =>
        {
            LoadHistoryRecord(m.Value);
        });
    }

    /// <summary>
    /// 计算命令
    /// </summary>
    [RelayCommand]
    private void Calculate()
    {
        var sourceSystem = new CoordinateSystem(
            new Point3D(SourceP1X, SourceP1Y, SourceP1Z),
            new Point3D(SourceP2X, SourceP2Y, SourceP2Z)
        );

        var targetSystem = new CoordinateSystem(
            new Point3D(TargetP1X, TargetP1Y, TargetP1Z),
            new Point3D(TargetP2X, TargetP2Y, TargetP2Z)
        );

        _lastResult = _calculationService.Calculate(sourceSystem, targetSystem);

        if (_lastResult.IsValid)
        {
            TranslationX = _lastResult.TranslationX.ToString("F3");
            TranslationY = _lastResult.TranslationY.ToString("F3");
            TranslationZ = _lastResult.TranslationZ.ToString("F3");

            RotationX = $"{_lastResult.RotationX:F3}°";
            RotationY = $"{_lastResult.RotationY:F3}°";
            RotationZ = $"{_lastResult.RotationZ:F3}°";
        }
        else
        {
            TranslationX = TranslationY = TranslationZ = "N/A";
            RotationX = RotationY = RotationZ = _lastResult.ErrorMessage ?? "计算失败";
        }
    }

    /// <summary>
    /// 保存到历史记录命令
    /// </summary>
    [RelayCommand]
    private async Task SaveToHistoryAsync()
    {
        if (_lastResult == null || !_lastResult.IsValid)
        {
            return;
        }

        IsSaving = true;

        try
        {
            var id = await _historyService.SaveHistoryAsync(
                _lastResult,
                CalculationName,
                Description
            );

            if (id > 0)
            {
                // 保存成功，清空名称和描述
                CalculationName = null;
                Description = null;
            }
        }
        finally
        {
            IsSaving = false;
        }
    }

    /// <summary>
    /// 重置输入命令
    /// </summary>
    [RelayCommand]
    private void ResetInputs()
    {
        SourceP1X = SourceP1Y = SourceP1Z = 0.0;
        SourceP2X = 100.0;
        SourceP2Y = SourceP2Z = 0.0;

        TargetP1X = TargetP1Y = 10.0;
        TargetP1Z = 0.0;
        TargetP2X = 10.0;
        TargetP2Y = 110.0;
        TargetP2Z = 0.0;

        TranslationX = TranslationY = TranslationZ = "0.000";
        RotationX = RotationY = RotationZ = "0.000°";

        _lastResult = null;
    }

    /// <summary>
    /// 从历史记录加载数据
    /// </summary>
    private void LoadHistoryRecord(HistoryRecord record)
    {
        SourceP1X = record.SourceP1X;
        SourceP1Y = record.SourceP1Y;
        SourceP1Z = record.SourceP1Z;

        SourceP2X = record.SourceP2X;
        SourceP2Y = record.SourceP2Y;
        SourceP2Z = record.SourceP2Z;

        TargetP1X = record.TargetP1X;
        TargetP1Y = record.TargetP1Y;
        TargetP1Z = record.TargetP1Z;

        TargetP2X = record.TargetP2X;
        TargetP2Y = record.TargetP2Y;
        TargetP2Z = record.TargetP2Z;

        TranslationX = record.TranslationX.ToString("F3");
        TranslationY = record.TranslationY.ToString("F3");
        TranslationZ = record.TranslationZ.ToString("F3");

        RotationX = $"{record.RotationX:F3}°";
        RotationY = $"{record.RotationY:F3}°";
        RotationZ = $"{record.RotationZ:F3}°";
    }
}

/// <summary>
/// 加载历史记录的消息
/// </summary>
public class LoadHistoryRecordMessage
{
    public HistoryRecord Value { get; }

    public LoadHistoryRecordMessage(HistoryRecord record)
    {
        Value = record;
    }
}
