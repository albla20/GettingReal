using System;
using System.Collections.Generic;

namespace Vagtplan_Vekto.Models
{
    public class Admin : User
    {
        private List<Shift> shifts;

        public Admin(
            string firstName,
            string lastName,
            string initials,
            string password,
            string phonenumber,
            string email)
            : base(
                firstName,
                lastName,
                initials,
                password,
                phonenumber,
                email,
                "Admin")
        {
            shifts = new List<Shift>();
        }

        public void CreateUser(User user)
        {
            // UserFileRepository skal senere gemme brugeren.
        }

        public void DeleteUser(User user)
        {
            // UserFileRepository skal senere slette brugeren.
        }

        public void CreateShift(
            DateTime date,
            TimeSpan start,
            TimeSpan end)
        {
            Shift shift = new Shift(
                date,
                start,
                end);

            shifts.Add(shift);
        }

        public void DeleteShift(Shift shift)
        {
            shifts.Remove(shift);
        }

        public void AssignUserToShift(
            User user,
            Shift shift)
        {
            if (shifts.Contains(shift))
            {
                shift.AssignUser(user);
            }
        }

        public List<Shift> GetShifts()
        {
            return shifts;
        }
    }
}