using System.Windows;

namespace Vagtplan_Vekto.Presentation;

public sealed class WpfDialogService : IDialogService
{
    public void ShowMessage(string message, string title = "Vagtplan")
    {
        MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public bool Confirm(string message, string title)
    {
        return MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes;
    }
}
