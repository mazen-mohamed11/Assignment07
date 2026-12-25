using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment07
{
    public class InternationalShipment : Shipment
    {
        private string _destinationCountry;
        private decimal _customsFee;

        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _destinationCountry = value;
                }
                else
                    Console.WriteLine("must assign a value for destination country");
            }
        }

        public decimal CustomsFee
        {
            get { return _customsFee; }
            set
            {
                if (value >= 0)
                {
                    _customsFee = value;
                }
                else
                    Console.WriteLine("invalid value must be a positive value");
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + ((decimal)Weight * 5) + CustomsFee; }
        }

        public InternationalShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (!string.IsNullOrWhiteSpace(destinationCountry))
            {
                _destinationCountry = destinationCountry;
            }
            if (customsFee >= 0)
            {
                _customsFee = customsFee;
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            base.PrintShipment();
            Console.WriteLine($"Destination Country: {DestinationCountry} ");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("International Customs Report: ");
            Console.WriteLine($"Tracking Code: {TrackingCode} ");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");

        }
    }
}