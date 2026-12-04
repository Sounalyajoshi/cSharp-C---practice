using System;


namespace Csharpstep6.Anonymous
{
    delegate string teacherDelegate(int age);
    class Teacher
    {
        public void Check()
        {
            teacherDelegate delteacher = delegate (int age)
            {
                if (age >= 40)
                {
                    return "experienced teacher";
                }
                else
                {
                    return "not experienced teacher";
                }
            };
            string result = delteacher(30);
            Console.WriteLine(result);

        }
    }
}
