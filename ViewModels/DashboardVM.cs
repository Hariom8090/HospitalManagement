using HospitalManagement.Models;

namespace HospitalManagement.ViewModels
{
    public class DashboardVM
    {
        public int PatientCount { get; set; }
        public int DoctorCount { get; set; }
        public int WardCount { get; set; }
        public int AppointmentCount { get; set; }
        public int BillingCount { get; set; }

        public List<Appointment> RecentAppointments { get; set; }
    }
}