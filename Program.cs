
using Hospital_Management_System;
using System;
using System.Collections.Generic;


using System;
using System.Collections.Generic;
using System.Linq;

namespace HospitalManagementSystem
{
    class Program
    {
        static List<Patient> patients;
        static List<Doctor> doctors;
        static List<Nurse> nurses;
        static List<Appointment> appointments;

        static DataStorage storage = new DataStorage();

        static void Main(string[] args)
        {
            patients = storage.LoadPatients();
            doctors = storage.LoadDoctors();
            nurses = storage.LoadNurses();

            appointments = storage.LoadAppointments(
                patients, doctors);

            while (true)
            {
                Console.WriteLine("\n===== HOSPITAL MANAGEMENT SYSTEM =====");
                Console.WriteLine("1. Add Patient");
                Console.WriteLine("2. Add Doctor");
                Console.WriteLine("3. Add Nurse");
                Console.WriteLine("4. Book Appointment");
                Console.WriteLine("5. View Patients");
                Console.WriteLine("6. View Doctors");
                Console.WriteLine("7. View Nurses");
                Console.WriteLine("8. View Appointments");
                Console.WriteLine("9. Exit");

                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddPatient();
                        break;

                    case "2":
                        AddDoctor();
                        break;

                    case "3":
                        AddNurse();
                        break;

                    case "4":
                        BookAppointment();
                        break;

                    case "5":
                        ViewPatients();
                        break;

                    case "6":
                        ViewDoctors();
                        break;

                    case "7":
                        ViewNurses();
                        break;

                    case "8":
                        ViewAppointments();
                        break;

                    case "9":
                        Console.WriteLine("Thank you!");
                        return;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }

        static void AddPatient()
        {
            Console.Write("Enter Patient ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
            {
                Console.WriteLine("Invalid Patient ID!");
                return;
            }

            if (patients.Any(p => p.PatientId == id))
            {
                Console.WriteLine("Patient ID already exists!");
                return;
            }

            Console.Write("Enter Patient Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Disease: ");
            string disease = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(disease))
            {
                Console.WriteLine("Name and disease are required!");
                return;
            }

            patients.Add(new Patient(name, id, disease));
            storage.SavePatients(patients);

            Console.WriteLine("Patient saved successfully!");
        }

        static void AddDoctor()
        {
            Console.Write("Enter Doctor Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Specialization: ");
            string spec = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(spec))
            {
                Console.WriteLine("All fields are required!");
                return;
            }

            doctors.Add(new Doctor(name, spec));
            storage.SaveDoctors(doctors);

            Console.WriteLine("Doctor saved successfully!");
        }

        static void AddNurse()
        {
            Console.Write("Enter Nurse Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Nurse Shift: ");
            string shift = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(shift))
            {
                Console.WriteLine("All fields are required!");
                return;
            }

            nurses.Add(new Nurse(name, shift));
            storage.SaveNurses(nurses);

            Console.WriteLine("Nurse saved successfully!");
        }

        static void BookAppointment()
        {
            if (patients.Count == 0 || doctors.Count == 0)
            {
                Console.WriteLine(
                    "Add at least one patient and doctor first.");
                return;
            }

            Console.Write("Enter Patient ID: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID!");
                return;
            }

            Patient patient = patients.FirstOrDefault(
                p => p.PatientId == id);

            if (patient == null)
            {
                Console.WriteLine("Patient not found!");
                return;
            }

            Console.WriteLine("\nAvailable Doctors:");

            for (int i = 0; i < doctors.Count; i++)
            {
                Console.WriteLine(
                    $"{i + 1}. {doctors[i].Name} - " +
                    $"{doctors[i].Specialization}");
            }

            Console.Write("Select Doctor Number: ");

            if (!int.TryParse(Console.ReadLine(), out int number) ||
                number < 1 || number > doctors.Count)
            {
                Console.WriteLine("Invalid doctor selection!");
                return;
            }

            Console.Write("Enter Appointment Time: ");
            string time = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(time))
            {
                Console.WriteLine("Time is required!");
                return;
            }

            appointments.Add(new Appointment(
                doctors[number - 1], patient, time));

            storage.SaveAppointments(appointments);

            Console.WriteLine("Appointment saved successfully!");
        }

        static void ViewPatients()
        {
            Console.WriteLine("\n--- Patient Records ---");

            if (patients.Count == 0)
            {
                Console.WriteLine("No patients found.");
                return;
            }

            foreach (Patient p in patients)
                p.DisplayInfo();
        }

        static void ViewDoctors()
        {
            Console.WriteLine("\n--- Doctor Records ---");

            if (doctors.Count == 0)
            {
                Console.WriteLine("No doctors found.");
                return;
            }

            foreach (Doctor d in doctors)
                d.DoWork();
        }

        static void ViewNurses()
        {
            Console.WriteLine("\n--- Nurse Records ---");

            if (nurses.Count == 0)
            {
                Console.WriteLine("No nurses found.");
                return;
            }

            foreach (Nurse n in nurses)
                n.DoWork();
        }

        static void ViewAppointments()
        {
            Console.WriteLine("\n--- Appointment Records ---");

            if (appointments.Count == 0)
            {
                Console.WriteLine("No appointments found.");
                return;
            }

            foreach (Appointment a in appointments)
                a.ShowAppointmentDetails();
        }
    }
}


