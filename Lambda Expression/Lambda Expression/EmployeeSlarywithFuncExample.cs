using System;
using System.Collections.Generic;
using System.Linq;


namespace Lambda_Expression
{
    class Employee
    {
        public int id {get;set;}

       public  double getEmpsalary { get; set; }

    }

    class FuncProgram
    {
        static void Main()
        {
            List<Employee> empsalary = new List<Employee>
            {
                new Employee{id=1,getEmpsalary=10000},
                new Employee{id=2,getEmpsalary=20000 },
                new Employee{id=4,getEmpsalary=40000}
               };
            Func<Employee, bool> maxSalary = (Employee emp) =>
            {
                return emp.getEmpsalary > 10000;
            };
            var result = empsalary.Where(maxSalary);
            foreach(var emp in result)
            {
                Console.WriteLine("Employee ID: " + emp.id);
                Console.WriteLine("Salary: " + emp.getEmpsalary);
            }

            }
        }
    }

