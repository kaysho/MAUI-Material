namespace MAUI.Material;

public interface IMaterialModalPage : IDisposable
{
    string MessageText { get; set; }
    Task DismissAsync();
}
