using System;

namespace BL.Dtos
{
    public class ApplicationStatisticsDto
    {
        public int TotalApplications { get; set; }
        public int PendingApplications { get; set; }
        public int ReviewedApplications { get; set; }
        public int AcceptedApplications { get; set; }
        public int RejectedApplications { get; set; }

        public double AcceptanceRate => TotalApplications > 0
            ? (AcceptedApplications * 100.0 / TotalApplications)
            : 0;

        public double RejectionRate => TotalApplications > 0
            ? (RejectedApplications * 100.0 / TotalApplications)
            : 0;
    }
}