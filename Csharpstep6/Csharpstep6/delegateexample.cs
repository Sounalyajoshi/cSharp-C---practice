using System;


namespace Csharpstep6
{
    delegate void studentJoin(string name);
    class Student
    {
        public void scienceDepartment(string name)
        {
            Console.WriteLine($"student {name} joins the science department");

        }
        public void ElectronicsDepartment(string name)
        {
            Console.WriteLine($"student {name} joins the Electronics department");
        }

        public void MechanicalDepartment(string name)
        {
            Console.WriteLine($"student {name} joins the Mechanical department");
        }

        public void CivilDepartment(string name)
        {
            Console.WriteLine($"student {name} joins the Civil department");
        }

    }
    
}
