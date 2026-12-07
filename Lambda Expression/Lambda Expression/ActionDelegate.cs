using System;

namespace Lambda_Expression
{
    class ActionDelegate
    {
        static void Main()
        {
            Action<string> employeeName = (string name) =>
            {
                Console.WriteLine("Employee Name: " + name);
            };

            employeeName("John");

            Action<int, int> multiply = (int a, int b) =>
            {
                int result = a * b;
                Console.WriteLine("Multiplication: " + result);
            };

            multiply(10, 20);

            Action<int, string, double> employeeDetails =
              (int id, string name, double salary) =>
               {
                 Console.WriteLine("Employee ID: " + id);
                 Console.WriteLine("Employee Name: " + name);
                 Console.WriteLine("Employee Salary: " + salary);
              };

            employeeDetails(101, "John", 30000);

            Action<double> discount = (double price) =>
            {
                double discountamount = price * 10 / 100;
                double finalPrice = price - discountamount;

                Console.WriteLine("actual price is:" + price);
                Console.WriteLine("after discount :" + discountamount);
                Console.WriteLine("Final Price: " + finalPrice);

            };
            discount(5000);


            Action<string, int> studentDetails = (string name, int age) =>
            {
                Console.WriteLine("student name is:" + name);
                Console.WriteLine("student age is:" + age);
            };

            studentDetails("janu", 12);

        }
    }
}
