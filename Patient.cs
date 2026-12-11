using System;
using System.Collections.Generic;
using System.Text;


namespace HospitalManagementSystem
{
    public class Patient
    {
        private string _name = "Unknown";

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public int PatientId { get; set; }
        public string Disease { get; set; }

        public Patient()
        {
            Name = "Unknown";
            PatientId = 0;
            Disease = "General Checkup";
        }

        public Patient(string name, int id, string disease)
        {
            Name = name;
            PatientId = id;
            Disease = disease;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine(
                $"ID: {PatientId}, Name: {Name}, Disease: {Disease}");
        }
    }
}



