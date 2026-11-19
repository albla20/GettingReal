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

        public bool TryCreateEmployee(
            string fullName,
            string username,
            string password,
            out string errorMessage)
        {
            fullName = fullName.Trim();
            username = username.Trim();

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "Alle felter er påkrævet.";
                return false;
            }

            if (userRepository.UsernameExists(username))
            {
                errorMessage = "Brugernavn findes allerede.";
                return false;
            }

            userRepository.CreateUser(
                fullName,
                username,
                password,
                "Employee");

            errorMessage = string.Empty;
            return true;
        }
    }
}