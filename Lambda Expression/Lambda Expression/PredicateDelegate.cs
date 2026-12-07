using System;


namespace Lambda_Expression
{
    class PredicateDelegate
    {
        static void Main()
        {
            Predicate<int> isEven = (int number) =>
            {
                return number % 2 == 0;
            };

            bool result = isEven(10);

            Console.WriteLine(result);

            Predicate<double> maxSalary = (double salary) =>
            {
                return salary > 30000;
            };

            bool MaxSal = maxSalary(40000);

            Console.WriteLine(MaxSal);

            Predicate<string> checkName = (string name) =>
            {
                return name.Length < 10;
            };

            bool isright=checkName("janu kulkarni");
            Console.WriteLine(isright);

            Predicate<int> isDivisible = (int number) =>
            {
                return number % 5 == 0;
            };

            bool check = isDivisible(25);

            Console.WriteLine(check);

            Predicate<double> checkPrice = (double price) =>
            {
                return price > 1000;
            };

            bool find = checkPrice(2500);

            Console.WriteLine(find);
        }
    }
}