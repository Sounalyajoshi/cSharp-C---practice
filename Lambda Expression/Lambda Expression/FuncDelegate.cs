using System;
using System.Collections.Generic;


namespace Lambda_Expression
{
   class FuncDelegate
    {

        static void Main()
        {
            Func<int, int, int> calculatorAdd = (int a, int b) =>
            {
                return a + b;
            };
            int result=calculatorAdd(10, 10); 
            Console.WriteLine("the addition value is"  + result) ;


            Func<string, string> greet = (string name) =>
            {
                return "hello"   +name+   "how are u!";
            };

            string greeting=greet("jaanu");
            Console.WriteLine(greeting);

            Func<int, int> SquareNum = (int num) =>
            {
                return num * num;
            };

            int squarenumber = SquareNum(10);
            Console.WriteLine(squarenumber);
            Func<double, double> empsalary = (double salary) => {
                return salary + (salary * 10 / 100);
            };
            double getemployeeSalary=empsalary(20000.70);
            Console.WriteLine("employee hike salary is:"+getemployeeSalary);


            Func<int, int> bonusPoint = (int marks) => marks + (marks + 10);
            //{
            //    return marks + (marks + 10);
            //};

            int finalMarks=bonusPoint(80);
            Console.WriteLine("after revaluvation his finalmarks is:" + finalMarks);

            Func<string, string> fruitsname = (string name) =>
            {
                return $"fruit name is:{name}";
            };

            string getfruit = fruitsname("mango");
            Console.WriteLine(getfruit);

            Func<double ,double> productPrice = (double price) =>
            {
                return price - (price*20 / 100);
            };
            double discountPrice = productPrice(4000);
            
            Console.WriteLine(discountPrice);

        }
    }
}
