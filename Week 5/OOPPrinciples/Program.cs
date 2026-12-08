namespace OOPPrinciples
{
    class Program
    {
        static void Main()
        {
            BankAccount account = new BankAccount("100007", 1000);
            Console.WriteLine($"Account Number: {account.AccountNumber}, Balance: {account.Balance:C}");
            account.Deposit(777);
            account.Withdraw(444);
            account.Withdraw(1500);
            account.Deposit(-10);
            Console.WriteLine($"final Balance: {account.Balance:C}");
            Console.WriteLine();

           
            VehicleDemo.Car car = new VehicleDemo.Car();
            car.Brand = "MAZDA";
            car.speed = 180;
            car.seat = 5;

            VehicleDemo.Bike Bike = new VehicleDemo.Bike();
            Bike.Brand = "ROYAL ENFIELD";
            Bike.speed = 220;
            Bike.hasfairing = true;

            car.start();          
            car.DisplayInfo();    
            car.stop();

            Bike.start();
            Bike.DisplayInfo();
            Bike.stop();
            Console.WriteLine();



            
            Printer printer = new Printer();
            printer.Print("Hello from Print(string)");
            printer.Print(42);
            printer.Print("Repeat me", 3);
            Console.WriteLine();




            NepaliTeacher nepali = new NepaliTeacher();
            nepali.Name = "Hari";
            nepali.Teaching();
            nepali.SalaryInfo();

            EnglishTeacher english = new EnglishTeacher();
            english.Name = "Emma";
            english.Teaching();       
            english.SalaryInfo();
            Console.WriteLine();





            AbstractionDemo.Car abstractCar = new AbstractionDemo.Car();
            AbstractionDemo.Bike abstractBike = new AbstractionDemo.Bike();

            abstractCar.Display();
            abstractCar.StartEngine();
            abstractCar.StopEngine();
            Console.WriteLine();

            abstractBike.Display();
            abstractBike.StartEngine();
            abstractBike.StopEngine();
            Console.WriteLine();


            

            
            ElectronicsStore store = new ElectronicsStore();

            Laptop laptop = new Laptop("Dell", 999.99);
            Smartphone phone = new Smartphone("Samsung", 699.50);

            store.AddDevice(laptop);
            store.AddDevice(phone);
            store.ShowAllDeviceDetails();

            store.RemoveDevice(phone);
            store.ShowAllDeviceDetails();
        }
        
        

    }
}
