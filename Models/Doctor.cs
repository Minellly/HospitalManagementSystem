namespace HospitalManagementSystem.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public int DepartmentId { get; set; }

        // KRİTİK SATIR: Bu satır yoksa "Department" ismini çekemezsin
        public virtual Department? Department { get; set; }
    }
}
