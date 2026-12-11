using Hospital_Management_System;
using System;
using System;
using System.Collections.Generic;
using System.Text;


using System;

namespace HospitalManagementSystem
{
    public class Nurse : IWorkable
    {
        public string Name { get; set; }
        public string Shift { get; set; }

        public Nurse(string name, string shift)
        {
            Name = name;
            Shift = shift;
        }

        public void DoWork()
        {
            Console.WriteLine(
                $"Nurse {Name} is working in {Shift} shift.");
        }
    }
}


