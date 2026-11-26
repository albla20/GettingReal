using System;
using System.Collections.Generic;
using Vagtplan_Vekto.Application.Interfaces;
using Vagtplan_Vekto.Models;
using System.Linq;

namespace Vagtplan_Vekto.Application.Services
{
    public class ShiftService
    {
        private readonly IShiftRepository shiftRepository;

        public ShiftService(IShiftRepository shiftRepository)
        {
            this.shiftRepository = shiftRepository;
        }

        public IReadOnlyList<Shift> GetAllShifts()
        {
            return shiftRepository.GetAll();
        }
        public IReadOnlyList<Shift> GetAvailableShifts()
        {
            return shiftRepository.GetAll()
                .Where(shift => shift.Status == ShiftStatus.Available)
                .ToList();
        }

        public void ReleaseShift(Shift shift, User user, IEnumerable<Shift> allShifts)
        {
            if (shift.Status != ShiftStatus.Assigned)
            {
                throw new InvalidOperationException("Vagten er ikke tildelt.");
            }

            if (!string.Equals(shift.EmployeeName, user.FullName, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Du kan kun afmelde dine egne vagter.");
            }

            DateTime shiftStart = shift.GetDate().Date.Add(shift.GetPlannedStart());

            if (shiftStart <= DateTime.Now)
            {
                throw new InvalidOperationException("Du kan kun afmelde fremtidige vagter.");
            }

            shift.MarkAvailable();
            shiftRepository.SaveAll(allShifts);
        }

        public void CreateShift(DateTime date,TimeSpan start,TimeSpan end,string note,string employeeName)
        {
            if (end <= start)
            {
                throw new ArgumentException("Sluttid skal være efter starttid.");
            }

            Shift shift = new Shift(date,start,end,note,employeeName);

            shiftRepository.Add(shift);
        }
        public void TakeShift(Shift shift, User user, IEnumerable<Shift> allShifts)
        {
            if (shift.Status != ShiftStatus.Available)
            {
                throw new InvalidOperationException("Vagten er ikke længere ledig.");
            }

            DateTime shiftStart = shift.GetDate().Date.Add(shift.GetPlannedStart());

            if (shiftStart <= DateTime.Now)
            {
                throw new InvalidOperationException("Du kan kun tage en fremtidig vagt.");
            }

            shift.AssignUser(user);
            shiftRepository.SaveAll(allShifts);
        }
        public void DeleteShift(Shift shift)
        {
            shiftRepository.Delete(shift);
        }

        public void SaveShifts(IEnumerable<Shift> shifts)
        {
            shiftRepository.SaveAll(shifts);
        }
    }
}
