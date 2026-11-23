using Vagtplan_Vekto.Application.Interfaces;
using Vagtplan_Vekto.Models;
using System.Collections.Generic;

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
        public bool TryDeleteEmployee(User actor, string initials, out string errorMessage)
        {
            if (!actor.IsAdmin())
            {
                errorMessage = "Kun admin kan fjerne medarbejdere!"; 
                return false;
            }
            initials = initials.Trim();
            if (!string.IsNullOrWhiteSpace(initials))
            {
                errorMessage = "Medarbejder kan ikke identificeres!";
                return false;
            }
            if (!userRepository.UsernameExists(initials))
            {
                errorMessage = "Medarbejder findes ikke!";
                return false;
            }
            if (string.Equals(actor.GetInitials(), initials, StringComparison.OrdinalIgnoreCase))
            {
                errorMessage = "Du kan ikke slette adminbruger!";
                return false;
            }
            userRepository.DeleteUser(initials);
            errorMessage = string.Empty;
            return true;
            
        }
        public bool TryUpdateEmployee(string originalInitials,string fullName,string initials,string password,string email,int phonenumber,out string errorMessage)
        {
            fullName = fullName.Trim();
            initials = initials.Trim();
            email = email.Trim();

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(initials) ||
                string.IsNullOrWhiteSpace(email))
            {
                errorMessage = "Navn, initialer og email er påkrævet.";
                return false;
            }
            bool initialsChanged =
                !string.Equals(
                    originalInitials,
                    initials,
                    StringComparison.OrdinalIgnoreCase);

            if (initialsChanged && userRepository.UsernameExists(initials))
            {
                errorMessage = "Initialerne findes allerede.";
                return false;
            }
            userRepository.UpdateUser(originalInitials,fullName,initials,password,"Employee",email,phonenumber);

            errorMessage = string.Empty;
            return true;
        }
        public IReadOnlyList<User> GetEmployees()
        {
            List<User> employees = new List<User>();

            foreach (User user in userRepository.GetAllUsers())
            {
                if (user.GetRole() == "Employee")
                {
                    employees.Add(user);
                }
            }
            return employees;
        }
    }
}