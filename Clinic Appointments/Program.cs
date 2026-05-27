using System.Security.Cryptography;
using System.Text;

namespace ClinicAppointmentSystem
{
    class Appointment
    {
        public string RecordId { get; set; }

        public string PatientName { get; set; }

        public string PatientId { get; set; }

        public string DoctorName { get; set; }

        public string AppointmentDate { get; set; }

        public string Reason { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public bool IsActive { get; set; }

        public string Checksum { get; set; }
    }

    class Program
    {
        static string dataFolder = "Data";

        static string recordsFile = "Data/appointments.txt";

        static string auditFile = "Data/audit.log";

        static string reportFile = "Data/report.txt";

        static void Main(string[] args)
        {
            InitializeStorage();

            while (true)
            {
                Console.Clear();

                Console.WriteLine("===================================");
                Console.WriteLine("      CLINIC APPOINTMENT SYSTEM");
                Console.WriteLine("===================================");
                Console.WriteLine("1. Add Appointment");
                Console.WriteLine("2. View Appointments");
                Console.WriteLine("3. Search Appointment");
                Console.WriteLine("4. Update Appointment");
                Console.WriteLine("5. Soft Delete Appointment");
                Console.WriteLine("6. Hard Delete Appointment");
                Console.WriteLine("7. Generate Report");
                Console.WriteLine("8. Exit");
                Console.WriteLine("===================================");

                Console.Write("Enter choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddAppointment();
                        break;

                    case "2":
                        ViewAppointments();
                        break;

                    case "3":
                        SearchAppointment();
                        break;

                    case "4":
                        UpdateAppointment();
                        break;

                    case "5":
                        SoftDeleteAppointment();
                        break;

                    case "6":
                        HardDeleteAppointment();
                        break;

                    case "7":
                        GenerateReport();
                        break;

                    case "8":
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        Pause();
                        break;
                }
            }
        }

        static void InitializeStorage()
        {
            try
            {
                if (!Directory.Exists(dataFolder))
                {
                    Directory.CreateDirectory(dataFolder);
                }

                if (!File.Exists(recordsFile))
                {
                    File.Create(recordsFile).Close();
                }

                if (!File.Exists(auditFile))
                {
                    File.Create(auditFile).Close();
                }

                if (!File.Exists(reportFile))
                {
                    File.Create(reportFile).Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Initialization Error: " +
                    ex.Message);
            }
        }

        static void AddAppointment()
        {
            try
            {
                List<Appointment> appointments =
                    LoadAppointments();

                Appointment appointment =
                    new Appointment();

                appointment.RecordId =
                    Guid.NewGuid().ToString();

                Console.Write("Patient Name: ");
                appointment.PatientName =
                    Console.ReadLine();

                Console.Write("Patient ID: ");
                appointment.PatientId =
                    Console.ReadLine();

                Console.Write("Doctor Name: ");
                appointment.DoctorName =
                    Console.ReadLine();

                Console.Write("Appointment Date: ");
                appointment.AppointmentDate =
                    Console.ReadLine();

                Console.Write("Reason: ");
                appointment.Reason =
                    Console.ReadLine();

                appointment.CreatedAt =
                    DateTime.Now;

                appointment.UpdatedAt =
                    DateTime.Now;

                appointment.IsActive = true;

                if (!ValidateAppointment(
                    appointment))
                {
                    return;
                }

                appointment.Checksum =
                    GenerateChecksum(appointment);

                appointments.Add(appointment);

                SaveAppointments(appointments);

                LogAudit(
                    "ADD",
                    "Added Appointment ID: " +
                    appointment.RecordId);

                Console.WriteLine(
                    "\nAppointment added successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Error: " + ex.Message);

                LogAudit("ERROR", ex.Message);
            }

            Pause();
        }

        static void ViewAppointments()
        {
            try
            {
                List<Appointment> appointments =
                    LoadAppointments();

                Console.WriteLine(
                    "\n===== ACTIVE APPOINTMENTS =====\n");

                bool found = false;

                foreach (Appointment appointment
                    in appointments)
                {
                    if (appointment.IsActive)
                    {
                        found = true;

                        DisplayAppointment(
                            appointment);
                    }
                }

                if (!found)
                {
                    Console.WriteLine(
                        "No active appointments found.");
                }

                LogAudit(
                    "READ",
                    "Viewed appointments");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Error: " + ex.Message);

                LogAudit("ERROR", ex.Message);
            }

            Pause();
        }

        static void SearchAppointment()
        {
            try
            {
                List<Appointment> appointments =
                    LoadAppointments();

                Console.Write(
                    "Enter Patient Name: ");

                string keyword =
                    Console.ReadLine();

                Console.WriteLine(
                    "\n===== SEARCH RESULTS =====\n");

                bool found = false;

                foreach (Appointment appointment
                    in appointments)
                {
                    if (appointment.IsActive &&
                        appointment.PatientName
                        .Contains(
                            keyword,
                            StringComparison
                            .OrdinalIgnoreCase))
                    {
                        found = true;

                        DisplayAppointment(
                            appointment);
                    }
                }

                if (!found)
                {
                    Console.WriteLine(
                        "No matching appointment found.");
                }

                LogAudit(
                    "SEARCH",
                    "Search keyword: " +
                    keyword);
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Error: " + ex.Message);

                LogAudit("ERROR", ex.Message);
            }

            Pause();
        }

        static void UpdateAppointment()
        {
            try
            {
                List<Appointment> appointments =
                    LoadAppointments();

                Console.Write(
                    "Enter Record ID: ");

                string id =
                    Console.ReadLine();

                Appointment appointment =
                    appointments.FirstOrDefault(
                        a => a.RecordId == id);

                if (appointment == null)
                {
                    Console.WriteLine(
                        "Appointment not found.");

                    Pause();
                    return;
                }

                Console.Write(
                    "New Patient Name: ");

                appointment.PatientName =
                    Console.ReadLine();

                Console.Write(
                    "New Doctor Name: ");

                appointment.DoctorName =
                    Console.ReadLine();

                Console.Write(
                    "New Appointment Date: ");

                appointment.AppointmentDate =
                    Console.ReadLine();

                Console.Write(
                    "New Reason: ");

                appointment.Reason =
                    Console.ReadLine();

                appointment.UpdatedAt =
                    DateTime.Now;

                if (!ValidateAppointment(
                    appointment))
                {
                    return;
                }

                appointment.Checksum =
                    GenerateChecksum(
                        appointment);

                SaveAppointments(
                    appointments);

                LogAudit(
                    "UPDATE",
                    "Updated Appointment ID: " +
                    id);

                Console.WriteLine(
                    "\nAppointment updated successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Error: " + ex.Message);

                LogAudit("ERROR", ex.Message);
            }

            Pause();
        }

        static void SoftDeleteAppointment()
        {
            try
            {
                List<Appointment> appointments =
                    LoadAppointments();

                Console.Write(
                    "Enter Record ID: ");

                string id =
                    Console.ReadLine();

                Appointment appointment =
                    appointments.FirstOrDefault(
                        a => a.RecordId == id);

                if (appointment == null)
                {
                    Console.WriteLine(
                        "Appointment not found.");

                    Pause();
                    return;
                }

                appointment.IsActive = false;

                appointment.UpdatedAt =
                    DateTime.Now;

                SaveAppointments(
                    appointments);

                LogAudit(
                    "SOFT DELETE",
                    "Soft deleted Appointment ID: " +
                    id);

                Console.WriteLine(
                    "\nAppointment soft deleted.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Error: " + ex.Message);

                LogAudit("ERROR", ex.Message);
            }

            Pause();
        }

        static void HardDeleteAppointment()
        {
            try
            {
                List<Appointment> appointments =
                    LoadAppointments();

                Console.Write(
                    "Enter Record ID: ");

                string id =
                    Console.ReadLine();

                int removed =
                    appointments.RemoveAll(
                        a => a.RecordId == id);

                if (removed == 0)
                {
                    Console.WriteLine(
                        "Appointment not found.");

                    Pause();
                    return;
                }

                SaveAppointments(
                    appointments);

                LogAudit(
                    "HARD DELETE",
                    "Hard deleted Appointment ID: " +
                    id);

                Console.WriteLine(
                    "\nAppointment permanently deleted.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Error: " + ex.Message);

                LogAudit("ERROR", ex.Message);
            }

            Pause();
        }

        static void GenerateReport()
        {
            try
            {
                List<Appointment> appointments =
                    LoadAppointments();

                int totalAppointments = 0;

                Dictionary<string, int>
                    doctorCount =
                    new Dictionary<string, int>();

                foreach (Appointment appointment
                    in appointments)
                {
                    if (appointment.IsActive)
                    {
                        totalAppointments++;

                        if (doctorCount.ContainsKey(
                            appointment.DoctorName))
                        {
                            doctorCount[
                                appointment.DoctorName]++;
                        }
                        else
                        {
                            doctorCount.Add(
                                appointment.DoctorName,
                                1);
                        }
                    }
                }

                List<string> report =
                    new List<string>();

                report.Add(
                    "===== CLINIC REPORT =====");

                report.Add(
                    "Generated At: " +
                    DateTime.Now);

                report.Add("");

                report.Add(
                    "Total Active Appointments: " +
                    totalAppointments);

                report.Add("");

                report.Add(
                    "===== APPOINTMENTS PER DOCTOR =====");

                foreach (var item in doctorCount)
                {
                    report.Add(
                        item.Key + " - " +
                        item.Value);
                }

                File.WriteAllLines(
                    reportFile,
                    report);

                Console.WriteLine(
                    "\nReport generated successfully.");

                LogAudit(
                    "REPORT",
                    "Generated clinic report");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    "Error: " + ex.Message);

                LogAudit("ERROR", ex.Message);
            }

            Pause();
        }

        static bool ValidateAppointment(
            Appointment appointment)
        {
            if (string.IsNullOrWhiteSpace(
                appointment.PatientName))
            {
                Console.WriteLine(
                    "Patient Name is required.");

                Pause();
                return false;
            }

            if (string.IsNullOrWhiteSpace(
                appointment.PatientId))
            {
                Console.WriteLine(
                    "Patient ID is required.");

                Pause();
                return false;
            }

            if (string.IsNullOrWhiteSpace(
                appointment.DoctorName))
            {
                Console.WriteLine(
                    "Doctor Name is required.");

                Pause();
                return false;
            }

            if (string.IsNullOrWhiteSpace(
                appointment.AppointmentDate))
            {
                Console.WriteLine(
                    "Appointment Date is required.");

                Pause();
                return false;
            }

            if (string.IsNullOrWhiteSpace(
                appointment.Reason))
            {
                Console.WriteLine(
                    "Reason is required.");

                Pause();
                return false;
            }

            return true;
        }

        static List<Appointment>
            LoadAppointments()
        {
            List<Appointment> appointments =
                new List<Appointment>();

            try
            {
                string[] lines =
                    File.ReadAllLines(
                        recordsFile);

                foreach (string line in lines)
                {
                    try
                    {
                        string[] parts =
                            line.Split('|');

                        if (parts.Length != 10)
                        {
                            continue;
                        }

                        Appointment appointment =
                            new Appointment();

                        appointment.RecordId =
                            parts[0];

                        appointment.PatientName =
                            parts[1];

                        appointment.PatientId =
                            parts[2];

                        appointment.DoctorName =
                            parts[3];

                        appointment.AppointmentDate =
                            parts[4];

                        appointment.Reason =
                            parts[5];

                        appointment.CreatedAt =
                            DateTime.Parse(parts[6]);

                        appointment.UpdatedAt =
                            DateTime.Parse(parts[7]);

                        appointment.IsActive =
                            bool.Parse(parts[8]);

                        appointment.Checksum =
                            parts[9];

                        string verifyChecksum =
                            GenerateChecksum(
                                appointment);

                        if (verifyChecksum !=
                            appointment.Checksum)
                        {
                            LogAudit(
                                "CHECKSUM ERROR",
                                "Corrupted Record ID: " +
                                appointment.RecordId);

                            continue;
                        }

                        appointments.Add(
                            appointment);
                    }
                    catch
                    {
                        LogAudit(
                            "ERROR",
                            "Malformed record skipped.");
                    }
                }
            }
            catch (Exception ex)
            {
                LogAudit(
                    "ERROR",
                    ex.Message);
            }

            return appointments;
        }

        static void SaveAppointments(
            List<Appointment> appointments)
        {
            try
            {
                List<string> lines =
                    new List<string>();

                foreach (Appointment appointment
                    in appointments)
                {
                    string line =
                        appointment.RecordId + "|" +
                        appointment.PatientName + "|" +
                        appointment.PatientId + "|" +
                        appointment.DoctorName + "|" +
                        appointment.AppointmentDate + "|" +
                        appointment.Reason + "|" +
                        appointment.CreatedAt + "|" +
                        appointment.UpdatedAt + "|" +
                        appointment.IsActive + "|" +
                        appointment.Checksum;

                    lines.Add(line);
                }

                File.WriteAllLines(
                    recordsFile,
                    lines);
            }
            catch (Exception ex)
            {
                LogAudit(
                    "ERROR",
                    ex.Message);
            }
        }

        static string GenerateChecksum(
            Appointment appointment)
        {
            string rawData =
                appointment.RecordId +
                appointment.PatientName +
                appointment.PatientId +
                appointment.DoctorName +
                appointment.AppointmentDate +
                appointment.Reason;

            using (SHA256 sha256 =
                SHA256.Create())
            {
                byte[] bytes =
                    sha256.ComputeHash(
                        Encoding.UTF8.GetBytes(
                            rawData));

                return Convert
                    .ToBase64String(bytes);
            }
        }

        static void LogAudit(
            string action,
            string details)
        {
            try
            {
                string log =
                    DateTime.Now +
                    " | " +
                    action +
                    " | " +
                    details;

                File.AppendAllText(
                    auditFile,
                    log + Environment.NewLine);
            }
            catch
            {
                Console.WriteLine(
                    "Failed to write audit log.");
            }
        }

        static void DisplayAppointment(
            Appointment appointment)
        {
            Console.WriteLine(
                "--------------------------------");

            Console.WriteLine(
                "Record ID: " +
                appointment.RecordId);

            Console.WriteLine(
                "Patient Name: " +
                appointment.PatientName);

            Console.WriteLine(
                "Patient ID: " +
                appointment.PatientId);

            Console.WriteLine(
                "Doctor Name: " +
                appointment.DoctorName);

            Console.WriteLine(
                "Appointment Date: " +
                appointment.AppointmentDate);

            Console.WriteLine(
                "Reason: " +
                appointment.Reason);

            Console.WriteLine(
                "Created At: " +
                appointment.CreatedAt);

            Console.WriteLine(
                "Updated At: " +
                appointment.UpdatedAt);

            Console.WriteLine(
                "Is Active: " +
                appointment.IsActive);

            Console.WriteLine(
                "--------------------------------");
        }

        static void Pause()
        {
            Console.WriteLine(
                "\nPress Enter to continue...");

            Console.ReadLine();
        }
    }
}