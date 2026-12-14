using System.Windows;
using Vagtplan_Vekto.ViewModels;

namespace Vagtplan_Vekto.Views;

public sealed class WpfEmployeeDialog : IUserInteraction
{
    public bool Confirm(string message, string title)
    {
        MessageBoxResult result = MessageBox.Show(
            message,
            title,
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        return result == MessageBoxResult.Yes;
    }

    public void ShowMessage(string message)
    {
        MessageBox.Show(message);
    }

    public void ShowWarning(string message, string title)
    {
        MessageBox.Show(
            message,
            title,
            MessageBoxButton.OK,
            MessageBoxImage.Warning);
    }
}