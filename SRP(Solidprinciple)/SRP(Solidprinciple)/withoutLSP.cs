using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRP_Solidprinciple_
{
    class Vehicle
    {
        public virtual void start()
        {
            Console.WriteLine("vehicle start is moving");
        }
    }

    class Car : Vehicle
    {
        public override void start()
        {
            Console.WriteLine("car start movingon road");
        }

    }

    class Boat : Vehicle
    {
        public override void  start()
        {
            Console.WriteLine("boat cannot move on road");
        }
    }
    public class VehicleProgram
    {
        Vehicle vehicle;
        static void Main()
        {
            Vehicle vehicle = new Vehicle();
            vehicle.start();

            vehicle = new Boat();
            vehicle.start();

            vehicle = new Car();
            vehicle.start();
        }
    }

    public class Bird
    {
        public virtual void Fly()
        {
            Console.WriteLine("Bird is flying");
        }
    }

    public class Sparrow : Bird
    {
        public override void Fly()
        {
            Console.WriteLine("Sparrow is flying");
        }
    }
    public class Penguin : Bird
    {
        public override void Fly()
        {
            Console.WriteLine("Penguin cannot fly");
        }
    }

    class BirdProgram
    {
        static void Main()
        {
            Bird bird;

            bird = new Sparrow();
            bird.Fly();

            bird = new Penguin();
            bird.Fly();
        }
    }


    
}
