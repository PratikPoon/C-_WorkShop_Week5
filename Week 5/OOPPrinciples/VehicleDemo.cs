namespace OOPPrinciples.VehicleDemo
{
    public class Vehicle
    {
        public string Brand = "";
        public double speed;
        public void start()
        {
            Console.WriteLine($"{Brand} is starting");
        }
        public void stop()
        {
            Console.WriteLine($"{Brand} is stopped");
        }
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Brand: {Brand}, Speed: {speed}km/h");
        }
    }
    public class Car : Vehicle
    {
        public int seat;
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Type: Car, Seats: {seat}");
        }
    }
    public class Bike : Vehicle
    {
        public bool hasfairing;
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Type: bike, Fairing: {hasfairing}");
        }    
    }
}