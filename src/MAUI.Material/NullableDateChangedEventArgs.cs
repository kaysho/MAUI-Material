namespace MAUI.Material;

public sealed class NullableDateChangedEventArgs(DateTime? oldDate, DateTime? newDate) : EventArgs
{
    public DateTime? OldDate { get; set; } = oldDate;
    public DateTime? NewDate { get; set; } = newDate;
}
