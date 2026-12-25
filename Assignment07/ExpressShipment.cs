using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment07
{
    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;

        public decimal ExtraFee
        {
            get { return _extraFee; }
            set
            {
                if (value >= 0)
                {
                    _extraFee = value;
                }
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + ((decimal)Weight * 5) + ExtraFee; }
        }

        public ExpressShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (extraFee >= 0)
            {
                _extraFee = extraFee;
            }
            else
                Console.WriteLine("invalid extra fee");
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            base.PrintShipment();
            Console.WriteLine($"Extra Fee: {ExtraFee}");
        }
    }
}