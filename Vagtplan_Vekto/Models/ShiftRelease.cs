using System;

namespace Vagtplan_Vekto.Models
{
    public class ShiftRelease
    {
        private string reason;
        private DateTime releasedAt;
        private ReleaseStatus status;
        private Shift shift;

        public ShiftRelease(
            Shift shift,
            string reason)
        {
            this.shift = shift;
            this.reason = reason;
            releasedAt = DateTime.Now;
            status = ReleaseStatus.PENDING;
        }

        public void UpdateStatus(
            ReleaseStatus status)
        {
            this.status = status;
        }

        public string GetReason()
        {
            return reason;
        }

        public ReleaseStatus GetStatus()
        {
            return status;
        }

        public Shift GetShift()
        {
            return shift;
        }
    }
}