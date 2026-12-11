using System;
using System.Collections.Generic;
using System.Text;


using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace HospitalManagementSystem
{
    public class DataStorage
    {
        private readonly string folder =
            Path.Combine(AppContext.BaseDirectory, "Data");

        public DataStorage()
        {
            Directory.CreateDirectory(folder);
        }

        private string Clean(string value)
        {
            return (value ?? "").Replace("|", "/")
                                .Replace("\r", " ")
                                .Replace("\n", " ");
        }

        private string PathFor(string file)
        {
            return Path.Combine(folder, file);
        }

        public void SavePatients(List<Patient> patients)
        {
            var lines = patients.Select(p =>
                $"{p.PatientId}|{Clean(p.Name)}|{Clean(p.Disease)}");

            File.WriteAllLines(PathFor("Patients.txt"), lines);
        }

        public List<Patient> LoadPatients()
        {
            var list = new List<Patient>();
            string path = PathFor("Patients.txt");

            if (!File.Exists(path)) return list;

            foreach (string line in File.ReadAllLines(path))
            {
                string[] data = line.Split('|');

                if (data.Length == 3 &&
                    int.TryParse(data[0], out int id))
                {
                    list.Add(new Patient(data[1], id, data[2]));
                }
            }

            return list;
        }

        public void SaveDoctors(List<Doctor> doctors)
        {
            var lines = doctors.Select(d =>
                $"{Clean(d.Name)}|{Clean(d.Specialization)}");

            File.WriteAllLines(PathFor("Doctors.txt"), lines);
        }

        public List<Doctor> LoadDoctors()
        {
            var list = new List<Doctor>();
            string path = PathFor("Doctors.txt");

            if (!File.Exists(path)) return list;

            foreach (string line in File.ReadAllLines(path))
            {
                string[] data = line.Split('|');

                if (data.Length == 2)
                    list.Add(new Doctor(data[0], data[1]));
            }

            return list;
        }

        public void SaveNurses(List<Nurse> nurses)
        {
            var lines = nurses.Select(n =>
                $"{Clean(n.Name)}|{Clean(n.Shift)}");

            File.WriteAllLines(PathFor("Nurses.txt"), lines);
        }

        public List<Nurse> LoadNurses()
        {
            var list = new List<Nurse>();
            string path = PathFor("Nurses.txt");

            if (!File.Exists(path)) return list;

            foreach (string line in File.ReadAllLines(path))
            {
                string[] data = line.Split('|');

                if (data.Length == 2)
                    list.Add(new Nurse(data[0], data[1]));
            }

            return list;
        }

        public void SaveAppointments(List<Appointment> appointments)
        {
            var lines = appointments.Select(a =>
                $"{a.HospitalPatient.PatientId}|" +
                $"{Clean(a.AssignedDoctor.Name)}|{Clean(a.Time)}");

            File.WriteAllLines(PathFor("Appointments.txt"), lines);
        }

        public List<Appointment> LoadAppointments(
            List<Patient> patients, List<Doctor> doctors)
        {
            var list = new List<Appointment>();
            string path = PathFor("Appointments.txt");

            if (!File.Exists(path)) return list;

            foreach (string line in File.ReadAllLines(path))
            {
                string[] data = line.Split('|');

                if (data.Length != 3 ||
                    !int.TryParse(data[0], out int id))
                    continue;

                Patient patient = patients.FirstOrDefault(
                    p => p.PatientId == id);

                Doctor doctor = doctors.FirstOrDefault(
                    d => d.Name == data[1]);

                if (patient != null && doctor != null)
                {
                    list.Add(new Appointment(
                        doctor, patient, data[2]));
                }
            }

            return list;
        }
    }
}

