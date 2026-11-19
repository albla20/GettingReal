using Vagtplan_Vekto.Application.Interfaces;

namespace Vagtplan_Vekto.Application.Services
{
    public class EmployeeService
    {
        private readonly IUserRepository userRepository;

        public EmployeeService(IUserRepository userRepository)
        {
            this.userRepository = userRepository;
        }

        public bool TryCreateEmployee(string fullName, string initials, string password, string email, int phonenumber, out string errorMessage)
        {
            fullName = fullName.Trim();
            initials = initials.Trim();

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(initials) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(email))
            {
                errorMessage = "Alle felter er påkrævet.";
                return false;
            }

            if (userRepository.UsernameExists(initials))
            {
                errorMessage = "Initialerne findes allerede.";
                return false;
            }
            userRepository.CreateUser(fullName, initials, password, "Employee", email, phonenumber);
            errorMessage = string.Empty;
            return true;
        }
    }
}