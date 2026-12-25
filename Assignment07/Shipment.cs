using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment07
{
    public class Shipment
    {
        private string _trackingCode;
        private string _description;
        private double _weight;
        private decimal _deliveryfee;
        private DeliveryAddress _destination;



        public Shipment(string trackingCode)
        {
            _trackingCode = trackingCode;
            _description = "Unknown";
            _weight = 1;
            _deliveryfee = 50;
            _destination = new DeliveryAddress("default", "default", 1);
        }

        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            if (!string.IsNullOrWhiteSpace(trackingCode))
            {
                _trackingCode = trackingCode;
            }
            else
                Console.WriteLine("Invalid One");
            if (!string.IsNullOrWhiteSpace(description))
            {
                _description = description;
            }
            else
                Console.WriteLine("Invalid Value");
            if (weight > 0)
            {
                _weight = weight;
            }
            else
                Console.WriteLine("Invalid Value");
            if (deliveryFee > 0)
            {
                _deliveryfee = deliveryFee;
            }
            else
                Console.WriteLine("Invalid Value");

            _destination = destination;
        }


        public string TrackingCode
        {
            get { return _trackingCode; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _trackingCode = value;
                }
                else
                    Console.WriteLine("Invalid One");
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _description = value;
                }
                else
                    Console.WriteLine("Invalid Value");
            }
        }
        public double Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                {
                    _weight = value;
                }
                else
                    Console.WriteLine("The Weight must be greater than 0");
            }
        }

        public decimal DeliveryFee
        {
            get { return _deliveryfee; }
            private set
            {
                if (value > 0)
                {
                    _deliveryfee = value;
                }
                else
                    Console.WriteLine("The DeliveryFee must be greater than 0 ");
            }
        }

        public DeliveryAddress Destination
        {
            get { return _destination; }
            set { _destination = value; }
        }

        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + ((decimal)Weight * 5); }
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                _deliveryfee = newFee;
            }
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code : {_trackingCode}");
            Console.WriteLine($"Description : {_description}");
            Console.WriteLine($"Weight : {_weight}");
            Console.WriteLine($"DeliveryFee : {_deliveryfee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()} ");
            Console.WriteLine($"Estimated Cost : {EstimatedCost}");
        }

        public void UpdateWeight(double newWeight)
        {
            if (newWeight > 0)
            {
                Weight = newWeight;
            }
            Console.WriteLine(Weight);
        }

        public void UpdateWeight(double newWeight, double extraPackingWeight)
        {
            double totalWeight = newWeight + extraPackingWeight;
            if(newWeight > 0 && extraPackingWeight >= 0)
            {
                Weight = totalWeight;
            }
            Console.WriteLine(Weight);
        }
    }
}