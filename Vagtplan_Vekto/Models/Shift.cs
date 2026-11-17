using System;
using System.Collections.Generic;
using System.Text;

namespace Vagtplan_Vekto.Models
{
    public class Shift
    {
        private DateTime date;
        private TimeSpan plannedStart;
        private TimeSpan plannedEnd;
        private User? assignedUser;

        public Shift(
            DateTime date,
            TimeSpan plannedStart,
            TimeSpan plannedEnd)
        {
            this.date = date;
            this.plannedStart = plannedStart;
            this.plannedEnd = plannedEnd;
            assignedUser = null;
        }

        public bool IsAvailable()
        {
            return assignedUser == null;
        }

        public void AssignUser(User user)
        {
            assignedUser = user;
        }

        public void RemoveUser()
        {
            assignedUser = null;
        }

        public ShiftRelease Release(
            string reason)
        {
            assignedUser = null;

            return new ShiftRelease(
                this,
                reason);
        }

        public DateTime GetDate()
        {
            return date;
        }

        public TimeSpan GetPlannedStart()
        {
            return plannedStart;
        }

        public TimeSpan GetPlannedEnd()
        {
            return plannedEnd;
        }

        public User? GetAssignedUser()
        {
            return assignedUser;
        }
    }
}
