using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment07
{
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode,string description,double weight,decimal deliveryFee,DeliveryAddress destination,string destinationCountry,decimal customsFee):base(trackingCode,description,weight,deliveryFee,destination,destinationCountry,customsFee)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Priority International Customs Report:");
            Console.WriteLine($"Tracking Code: {TrackingCode} ");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
            Console.WriteLine("This is the sealed override method");
        }
    }
}