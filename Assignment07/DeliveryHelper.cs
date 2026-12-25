using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment07
{
    public struct DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            Console.WriteLine("Printing Using DeliveryHelper:");
            shipment.PrintShipment();
            Console.WriteLine("##################################");
        }
    }
}