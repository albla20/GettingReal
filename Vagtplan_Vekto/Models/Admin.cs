namespace Vagtplan_Vekto.Models
{
    public class Admin : User
    {
        public Admin(
            string firstName,
            string lastName,
            string initials,
            string password,
            string email,
            int phonenumber)
            : base(
                firstName,
                lastName,
                initials,
                password,
                "Admin",
                email,
                phonenumber)
        {
        }

        public void CreateUser(User user)
        {
            // UserFileRepository skal senere gemme brugeren.
        }

        public void DeleteUser(User user)
        {
            // UserFileRepository skal senere slette brugeren.
        }
    }
}