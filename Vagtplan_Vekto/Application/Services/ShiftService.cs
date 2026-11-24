using System;
using System.Collections.Generic;
using Vagtplan_Vekto.Application.Interfaces;
using Vagtplan_Vekto.Models;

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

        public void CreateShift(DateTime date,TimeSpan start,TimeSpan end,string note,string employeeName)
        {
            if (end <= start)
            {
                throw new ArgumentException("Sluttid skal være efter starttid.");
            }

            Shift shift = new Shift(date,start,end,note,employeeName);

            shiftRepository.Add(shift);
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
