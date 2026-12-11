using System;
using System.Collections.Generic;
using System.Text;


using System;


using System;

namespace HospitalManagementSystem
{
    public class Appointment
    {
        public Doctor AssignedDoctor { get; set; }
        public Patient HospitalPatient { get; set; }
        public string Time { get; set; }

        public Appointment(Doctor doctor, Patient patient, string time)
        {
            AssignedDoctor = doctor;
            HospitalPatient = patient;
            Time = time;
        }

        public void ShowAppointmentDetails()
        {
            Console.WriteLine(
                $"Patient: {HospitalPatient.Name}, " +
                $"Doctor: {AssignedDoctor.Name}, Time: {Time}");
        }
    }
}


