using System;


namespace Csharpstep6
{
   class program
    {
        static void Main()
        {
            Student student = new Student();
            studentJoin join = new studentJoin(student.scienceDepartment);
            join = student.ElectronicsDepartment;
            join("peter");
            join = student.MechanicalDepartment;
            join = student.CivilDepartment;
            join("John");
            Console.WriteLine("---------------------------");

            Resturant resturant = new Resturant();
            KitchenSection kitchen;

            kitchen = resturant.mainCourseSection;
            kitchen("pasta");
            kitchen = resturant.dessertSection;
            kitchen("cake");
            kitchen = resturant.drinksSection;
            kitchen("juice");


        }
    }

        
}
