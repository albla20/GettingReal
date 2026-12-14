namespace Vagtplan_Vekto.ViewModels;

public interface IUserInteraction
{
    bool Confirm(string message, string title);
    void ShowMessage(string message);
    void ShowWarning(string message, string title);
}
