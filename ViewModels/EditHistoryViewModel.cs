using BaseOnLine.Models;
using BaseOnLine.Services;

namespace BaseOnLine.ViewModels;

using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using BaseOnLine.Models;
using BaseOnLine.Services;

public partial class EditHistoryViewModel : ViewModelBase
{
    private readonly ICalculationService _calculationService;
    private readonly IHistoryService _historyService;
    private readonly int _recordId;

    // 原坐标系 - 点1
    [ObservableProperty]
    private double _sourceP1X;

    [ObservableProperty]
    private double _sourceP1Y;

    [ObservableProperty]
    private double _sourceP1Z;

    // 原坐标系 - 点2
    [ObservableProperty]
    private double _sourceP2X;

    [ObservableProperty]
    private double _sourceP2Y;

    [ObservableProperty]
    private double _sourceP2Z;

    // 目标坐标系 - 点1
    [ObservableProperty]
    private double _targetP1X;

    [ObservableProperty]
    private double _targetP1Y;

    [ObservableProperty]
    private double _targetP1Z;

    // 目标坐标系 - 点2
    [ObservableProperty]
    private double _targetP2X;

    [ObservableProperty]
    private double _targetP2Y;

    [ObservableProperty]
    private double _targetP2Z;

    // 计算结果显示（只读）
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

    // 名称和描述
    [ObservableProperty]
    private string? _calculationName;

    [ObservableProperty]
    private string? _description;

    [ObservableProperty]
    private bool _isSaving;

    [ObservableProperty]
    private string? _errorMessage;

    // 保存对话框结果
    public bool DialogResult { get; internal set; }

    public EditHistoryViewModel(
        ICalculationService calculationService,
        IHistoryService historyService,
        HistoryRecord record)
    {
        _calculationService = calculationService;
        _historyService = historyService;
        _recordId = record.Id;

        // 加载历史记录数据
        LoadRecord(record);

        // 自动计算
        Recalculate();
    }

    /// <summary>
    /// 加载记录数据
    /// </summary>
    private void LoadRecord(HistoryRecord record)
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

        CalculationName = record.CalculationName;
        Description = record.Description;
    }

    /// <summary>
    /// 重新计算命令
    /// </summary>
    [RelayCommand]
    private void Recalculate()
    {
        var sourceSystem = new CoordinateSystem(
            new Point3D(SourceP1X, SourceP1Y, SourceP1Z),
            new Point3D(SourceP2X, SourceP2Y, SourceP2Z)
        );

        var targetSystem = new CoordinateSystem(
            new Point3D(TargetP1X, TargetP1Y, TargetP1Z),
            new Point3D(TargetP2X, TargetP2Y, TargetP2Z)
        );

        var result = _calculationService.Calculate(sourceSystem, targetSystem);

        if (result.IsValid)
        {
            TranslationX = result.TranslationX.ToString("F3");
            TranslationY = result.TranslationY.ToString("F3");
            TranslationZ = result.TranslationZ.ToString("F3");

            RotationX = $"{result.RotationX:F3}°";
            RotationY = $"{result.RotationY:F3}°";
            RotationZ = $"{result.RotationZ:F3}°";

            ErrorMessage = null;
        }
        else
        {
            TranslationX = TranslationY = TranslationZ = "N/A";
            RotationX = RotationY = RotationZ = "N/A";
            ErrorMessage = result.ErrorMessage;
        }
    }

    /// <summary>
    /// 保存命令
    /// </summary>
    [RelayCommand]
    private async Task SaveAsync()
    {
        // 先重新计算确保数据最新
        Recalculate();

        if (!string.IsNullOrEmpty(ErrorMessage))
        {
            return;
        }

        IsSaving = true;

        try
        {
            // 构建更新的记录
            var sourceSystem = new CoordinateSystem(
                new Point3D(SourceP1X, SourceP1Y, SourceP1Z),
                new Point3D(SourceP2X, SourceP2Y, SourceP2Z)
            );

            var targetSystem = new CoordinateSystem(
                new Point3D(TargetP1X, TargetP1Y, TargetP1Z),
                new Point3D(TargetP2X, TargetP2Y, TargetP2Z)
            );

            var result = _calculationService.Calculate(sourceSystem, targetSystem);

            var updatedRecord = new HistoryRecord
            {
                Id = _recordId,
                SourceP1X = SourceP1X,
                SourceP1Y = SourceP1Y,
                SourceP1Z = SourceP1Z,
                SourceP2X = SourceP2X,
                SourceP2Y = SourceP2Y,
                SourceP2Z = SourceP2Z,
                TargetP1X = TargetP1X,
                TargetP1Y = TargetP1Y,
                TargetP1Z = TargetP1Z,
                TargetP2X = TargetP2X,
                TargetP2Y = TargetP2Y,
                TargetP2Z = TargetP2Z,
                TranslationX = result.TranslationX,
                TranslationY = result.TranslationY,
                TranslationZ = result.TranslationZ,
                RotationX = result.RotationX,
                RotationY = result.RotationY,
                RotationZ = result.RotationZ,
                CalculationName = CalculationName,
                Description = Description,
                UpdatedAt = DateTime.Now
            };

            var success = await _historyService.UpdateHistoryAsync(updatedRecord);

            if (success)
            {
                DialogResult = true;
            }
        }
        finally
        {
            IsSaving = false;
        }
    }

    /// <summary>
    /// 取消命令
    /// </summary>
    [RelayCommand]
    private void Cancel()
    {
        DialogResult = false;
    }
}
