using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Departmanlar (10 Adet)
            string[] deptNames = { "Cardiology", "Neurology", "Pediatrics", "Orthopedics", "General Surgery",
                               "Dermatology", "Oncology", "Psychiatry", "Radiology", "Urology" };
            var departments = new List<Department>();
            for (int i = 1; i <= 10; i++) { departments.Add(new Department { Id = i, Name = deptNames[i - 1] }); }
            modelBuilder.Entity<Department>().HasData(departments);

            // 2. Doktorlar (50 Adet)
            string[] fullDoctorList = {
                "Dr. Canan Karatay", "Dr. Özgür Bolat", "Dr. Ender Saraç", "Dr. Ferit Belder", "Dr. Ayça Kaya",
                "Dr. Mehmet Öz", "Dr. Banu Çiftçi", "Dr. İbrahim Saraçoğlu", "Dr. Osman Müftüoğlu", "Dr. Halit Yerebakan",
                "Dr. Sinan Canan", "Dr. Yankı Yazgan", "Dr. Kemal Sayar", "Dr. Gülseren Budayıcıoğlu", "Dr. Üstün Dökmen",
                "Dr. Erkan Topuz", "Dr. Canfeza Sezgin", "Dr. Yavuz Dizdar", "Dr. Alper Çelik", "Dr. Murat Aksoy",
                "Dr. Selçuk İnanlı", "Dr. Fevzi Özgönül", "Dr. Gökhan Mamur", "Dr. Ayşegül Çoruhlu", "Dr. Serkan Aygın",
                "Dr. Koray Erdoğan", "Dr. Alp Arslan", "Dr. Belma Bayar", "Dr. Cihan Aksoy", "Dr. Deniz Şener",
                "Dr. Emre Arslan", "Dr. Fahrettin Koca", "Dr. Günseli Baş", "Dr. Hande Ulusal", "Dr. Itır Erhart",
                "Dr. Jale Necdet", "Dr. Kerem Dündar", "Dr. Lale Ergene", "Dr. Mert Dumantepe", "Dr. Neslihan İskit",
                "Dr. Orhan Kural", "Dr. Pelin Alp", "Dr. Rıza Nur", "Dr. Sadi Konuk", "Dr. Tevfik Özlü",
                "Dr. Umut Akyol", "Dr. Vefik Uluç", "Dr. Yahya Laleli", "Dr. Zehra Neşe", "Dr. Ahmet Mete"
            };

            var doctors = new List<Doctor>();
            for (int i = 1; i <= 50; i++)
            {
                doctors.Add(new Doctor { Id = i, FullName = fullDoctorList[i - 1], DepartmentId = (i % 10) + 1 });
            }
            modelBuilder.Entity<Doctor>().HasData(doctors);

            // 3. Hastalar (50 Adet)
            string[] fullPatientList = {
                "Ahmet Yılmaz", "Zeynep Demir", "Mustafa Kaya", "Elif Şahin", "Mehmet Aydın",
                "Fatma Çelik", "Hüseyin Öztürk", "Ayşe Erdem", "Murat Arslan", "Selin Doğan",
                "Gökhan Kılıç", "Merve Koç", "Burak Özkan", "Aslıhan Aksoy", "Emre Bulut",
                "Pınar Deniz", "Kaan Urgancıoğlu", "Beren Saat", "Kıvanç Tatlıtuğ", "Hazal Kaya",
                "Aras Bulut İynemli", "Dilan Çiçek Deniz", "Çağatay Ulusoy", "Serenay Sarıkaya", "Halit Ergenç",
                "Bergüzar Korel", "Kenan İmirzalıoğlu", "Sinem Kobal", "Burak Özçivit", "Fahriye Evcen",
                "Neslihan Atagül", "Kadir Doğulu", "Eda Ece", "Şevval Sam", "Onur Tuna",
                "Taner Ölmez", "Sinem Ünsal", "Biran Damla Yılmaz", "Engin Akyürek", "Tuba Büyüküstün",
                "Demit Özdemir", "Can Yaman", "Özge Gürel", "Serkan Çayoğlu", "Alina Boz",
                "Tarık Emir Tekin", "Melis Sezen", "Cansu Dere", "Caner Cindoruk", "Berkay Ateş"
            };

            var patients = new List<Patient>();
            for (int i = 1; i <= 50; i++)
            {
                patients.Add(new Patient
                {
                    Id = i,
                    FullName = fullPatientList[i - 1],
                    Phone = $"0532-{i + 200}-4455",
                    BirthDate = new DateTime(1960 + (i % 45), (i % 12) + 1, (i % 28) + 1)
                });
            }
            modelBuilder.Entity<Patient>().HasData(patients);

            // 4. Randevular (20 Adet) - YENİ EKLENEN KISIM
            var appointments = new List<Appointment>();
            for (int i = 1; i <= 20; i++)
            {
                appointments.Add(new Appointment
                {
                    Id = i,
                    PatientId = i, // Mevcut hastalarla eşleşir
                    DoctorId = (i % 10) + 1, // Mevcut doktorlarla eşleşir
                    AppointmentDate = DateTime.Now.AddDays(i), // Gelecek tarihlere randevu atar
                    Description = $"Genel Kontrol - Muayene {i}"
                });
            }
            modelBuilder.Entity<Appointment>().HasData(appointments);
        }
    }
}