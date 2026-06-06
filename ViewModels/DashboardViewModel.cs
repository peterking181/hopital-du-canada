namespace HospitalNLH.ViewModels;

public class DashboardViewModel
{
    public int TotalPatients { get; set; }
    public int TotalDoctors { get; set; }
    public int ActiveAdmissions { get; set; }
    public int TodayConsultations { get; set; }
    public int AvailableBeds { get; set; }
    public int TotalBeds { get; set; }
    public int PendingLeaves { get; set; }

    public List<RecentAdmissionItem> RecentAdmissions { get; set; } = new();
    public List<TodayConsultationItem> TodaySchedule { get; set; } = new();
}

public class RecentAdmissionItem
{
    public string PatientName { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public DateTime AdmissionDate { get; set; }
    public bool IsActive { get; set; }
}

public class TodayConsultationItem
{
    public string PatientName { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public DateTime Time { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}
