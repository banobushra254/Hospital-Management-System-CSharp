using Hospital_Management_System;
using System;
using System;
using System.Collections.Generic;
using System.Text;


using System;

namespace HospitalManagementSystem
{
    public class Doctor : IWorkable
    {
        public string Name { get; set; }
        public string Specialization { get; set; }

        public Doctor(string name, string spec)
        {
            Name = name;
            Specialization = spec;
        }

        public void DoWork()
        {
            Console.WriteLine(
                $"Doctor {Name} works in {Specialization} department.");
        }
    }
}


