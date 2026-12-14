using Vagtplan_Vekto.Models;

namespace Vagtplan_Vekto.ViewModels;

public sealed class EmployeeListItem
{
    public User User { get; }

    public string DisplayName => $"{User.GetFirstName()} {User.GetLastName()} ({User.GetInitials()})";

    public string ContactInformation => $"{User.GetEmail()}  ·  {User.GetPhonenumber()}";

    public EmployeeListItem(User user)
    {
        User = user;
    }
}