using System;


namespace Lambda_Expression
{
    delegate string delegateResturant(string orderName);
    class LambdaExample
    {
        static void Main()
        {
            delegateResturant takeorder = (string orderName) =>
            {
                return "waiter: taking order " + orderName;

            };

            string prepareorder=takeorder("burger");
            Console.WriteLine(prepareorder);


        }

    }

    class school
    {
        delegate string addmissiondelegate(string name);
        delegate string AdmissionDelegate(string name);
        delegate bool AgeDelegate(int age);
        delegate string BookInfo(string title);
        delegate int Area(int length, int width);
        delegate string Hotel(string itemName);

        static void Main()
        {
            addmissiondelegate newAddmission = (string name) =>
            {
                return "new student entering name his name is:" + name;
            };

            string getstudent=newAddmission("john");
            Console.WriteLine(getstudent);



            AdmissionDelegate admission = (name) =>
            {
                return "Welcome " + name;
            };

            Console.WriteLine(admission("Smith"));


            AgeDelegate checkAge = (age) =>
            {
                return age >= 18;
            };

            Console.WriteLine(checkAge(25));


            BookInfo book = (title) =>
            {
                return "Book title is: " + title;
            };

            Console.WriteLine(book("CSharp Programming"));

            Area calculate = (length, width) =>
            {
                return length * width;
            };

            Console.WriteLine(calculate(10, 5));


           Hotel udapiHotel=  (string itemName) =>
            {
                return "the person order food is:" + itemName;
            };
            string getorder=udapiHotel("doosa");
            Console.WriteLine(getorder);
        }
    }
}
