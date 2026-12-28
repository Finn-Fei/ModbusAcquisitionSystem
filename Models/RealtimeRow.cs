using System.ComponentModel;
using System.Runtime.CompilerServices;

public class RealtimeRow : INotifyPropertyChanged
{
    // 运行时关联键：设备ID + 点位ID，名称仅用于显示
    public string DeviceId { get; set; } = "";
    public string TagId { get; set; } = "";
    public string TagFullName { get; set; } = "";
    public string Unit { get; set; } = "";

    private double _value;
    public double Value
    {
        get => _value;
        set { _value = value; OnPropertyChanged(); }
    }

    private string _updateTime = "--";
    public string UpdateTime
    {
        get => _updateTime;
        set { _updateTime = value; OnPropertyChanged(); }
    }

    private string _status = "等待采集...";
    public string Status
    {
        get => _status;
        set { _status = value; OnPropertyChanged(); }
    }

    private bool _isError;
    public bool IsError
    {
        get => _isError;
        set { _isError = value; OnPropertyChanged(); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}