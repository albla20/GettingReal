namespace Vagtplan_Vekto.Presentation;

public interface IDialogService
{
    void ShowMessage(string message, string title = "Vagtplan");
    bool Confirm(string message, string title);
}
