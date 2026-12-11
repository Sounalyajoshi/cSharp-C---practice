using System;
using System.Collections.Generic;
using System.Text;

namespace StudentManagementSystem
{
   public interface Istudent
    {

        void DisplayDetails();
    }


    public class Student:Istudent
    {
        public void DisplayDetails()
        {
            Console.WriteLine("name is= rahul");
            Console.WriteLine("age is =22");
        }
        
    }
    public class School
    {
        Istudent _student;

        public School(Istudent student)
        {
            _student = student;
        }

        public void ShowStudent()
        {
            _student.DisplayDetails();
        }

    }
}
