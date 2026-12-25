using System;

namespace Assignment07
{
    class Program
    {
        static void Main(string[] args)
        {
            #region
            //Part01
            //Q1 (a) Method Overloading => defining multiple methods with the same name but have a different parameters and different data types in the same class.
            //       Method Overriding => redefining a method in a derived class (child class) that already exists in the base class (parent class) using virtual in the parent class to allow override in the child class.


            //Q1 (b) Static Binding => it is early binding because the method call is resolved at compile time before we run the program , it is commonly used with method overloading.
            //       Dynamic Binding => it is late binding because the method call is resolved at runtime based on the actual object type not the reference type after we run the program , it is commonly used with method overriding and polymorphism.
            #endregion
            #region
            //Q2 (a) it is used to prevent inheritance again on any class , that is mean this class is the last child.
            //   (b) Sealed Class => it is mean this class is the last child in this tree , no more inheritance.
            //       Sealed Method => it is mean no more modifying in this method , and use when i need to stop modifying or add any thing on this method.
            //   (c) No, because the sealed keyword prevents a method from being overridden in further derived classes , it is mean this is the last modifying.
            #endregion


            Driver driver = new Driver(1, "Mohamed", "01250123022");

            DeliveryCenter center01 = new DeliveryCenter();
            center01.driver = driver;

            DeliveryAddress standAddress = new DeliveryAddress("Alexandria", "Smouha", 15);
            StandardShipment stand01 = new StandardShipment("sh010", "laptops", 10, 500, standAddress);

            DeliveryAddress expressAddress = new DeliveryAddress("Alexandria", "fouad street", 20);
            ExpressShipment express01 = new ExpressShipment("ch010", "phones", 15, 700, expressAddress, 50);

            DeliveryAddress internationalAddress = new DeliveryAddress("Alexandria", "sidi gaber", 16);
            InternationalShipment inter01 = new InternationalShipment("kh0120", "Cars", 5000, 1000, internationalAddress, "London", 800);

            center01.AddShipment(stand01);
            center01.AddShipment(express01);
            center01.AddShipment(inter01);

            center01.PrintAllShipments();

            DeliveryHelper.PrintShipmentDetails(stand01);
            DeliveryHelper.PrintShipmentDetails(express01);
            DeliveryHelper.PrintShipmentDetails(inter01);

            Console.WriteLine("Updated Weight:");
            stand01.UpdateWeight(14);
            Console.WriteLine("Updated Weight after packing:");
            stand01.UpdateWeight(30, 55);

            Console.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");

            Shipment[] shipments = { stand01, express01, inter01 };
            foreach(Shipment shipment in shipments)
            {
                shipment.PrintShipment();
                Console.WriteLine("**********************************");
            }
        }
    }
}
