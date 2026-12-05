using System.ComponentModel;
using Microsoft.UI.Xaml.Media;
using VramMonitor.Services;

namespace VramMonitor.Models;

public sealed class ProcessDisplayRow : INotifyPropertyChanged
{
    public override string ToString() => $"{Name} (PID {PidText})";
    public event PropertyChangedEventHandler? PropertyChanged;
    public uint Pid { get; init; }
    public bool IsSystem { get; init; }
    public string Key => IsSystem ? "SYSTEM" : Pid.ToString();
    public string PidText => IsSystem ? "—" : Pid.ToString();
    public double RowOpacity => IsSystem ? 0.65 : 1;
    public string Name { get; private set; } = "";
    public string? ExePath { get; private set; }
    public DateTime? StartTimeUtc { get; private set; }
    public ulong LocalBytes { get; private set; }
    public ulong NonLocalBytes { get; private set; }
    public string DedicatedText => FormatHelper.FormatVram(LocalBytes);
    public string SharedText => FormatHelper.FormatVram(NonLocalBytes);
    public ImageSource? Icon { get; private set; }

    public void Update(string name, string? path, DateTime? startTimeUtc, ulong local, ulong shared)
    {
        bool identityChanged = ExePath != path || StartTimeUtc != startTimeUtc;
        ExePath = path; StartTimeUtc = startTimeUtc;
        if (Name != name)
        {
            Name = name;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Name)));
        }
        if (LocalBytes != local)
        {
            LocalBytes = local;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DedicatedText)));
        }
        if (NonLocalBytes != shared)
        {
            NonLocalBytes = shared;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SharedText)));
        }
        if (identityChanged && Icon != null)
        {
            Icon = null;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Icon)));
        }
    }

    public void SetIcon(ImageSource icon)
    {
        if (ReferenceEquals(Icon, icon)) return;
        Icon = icon;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Icon)));
    }
}
