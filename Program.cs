using System;

class ConveyorBeltCapacityCheck
{
    static void Main(string[] args)
    {
        Console.WriteLine("How many motors are carrying the packages?");
        int motors = int.Parse(Console.ReadLine());

        Console.WriteLine("How many kg of packages do we expect?");
        double weight = double.Parse(Console.ReadLine());

        double loadPerMotor = weight / motors;

        if (loadPerMotor <= 5.6)
        {
            Console.WriteLine("Yes! The conveyor belt can carry the packages.");
        }
        else
        {
            Console.WriteLine("No. The conveyor belt cannot carry the packages.");
        }
    }
}
