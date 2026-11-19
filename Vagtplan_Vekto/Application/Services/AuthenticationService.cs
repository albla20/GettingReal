using Vagtplan_Vekto.Application.Interfaces;
using Vagtplan_Vekto.Models;

namespace Vagtplan_Vekto.Application.Services
{
    public class AuthenticationService
    {
        private readonly IUserRepository userRepository;

        public AuthenticationService(IUserRepository userRepository)
        {
            this.userRepository = userRepository;
        }

        public User? Login(string initials, string password)
        {
            return userRepository.GetUser(initials, password);
        }
    }
}