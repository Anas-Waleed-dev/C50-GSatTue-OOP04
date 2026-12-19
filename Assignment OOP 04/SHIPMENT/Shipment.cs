using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_04.SHIPMENT
{
    public abstract class Shipment
    {

        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;
        private DeliveryAddress _destination;


        public string TrackingCode { get; private set; }

        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _description = value;
                }
            }
        }

        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                {
                    _weight = value;
                }
            }
        }


        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    _deliveryFee = value;
                }
            }
        }

        public DeliveryAddress Destination
        {
            get { return _destination; }
            set { _destination = value; }
        }


        public abstract decimal EstimatedCost
        {
            get;
        }

        public Shipment(string trackingCode)
       : this(trackingCode, "Unknown", 1, 50, "Unknown", "Unknown", 1)
        {
        }


        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee, string city,string street,int buildingNumber
           /* DeliveryAddress destination*/)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                throw new ArgumentException(
                    "Tracking code cannot be empty.");
            }

            TrackingCode = trackingCode;


            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;


            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = new DeliveryAddress(city,street,buildingNumber);
        }


        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }


        public abstract void PrintShipment();
        //{
        //    Console.WriteLine($"Tracking Code : {TrackingCode}");
        //    Console.WriteLine($"Description   : {Description}");
        //    Console.WriteLine($"Weight        : {Weight} KG");
        //    Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
        //    Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
        //    Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        //}
        //Method Over loading
        //1
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight >= 0)
            {
                Weight = newWeight;
            }
            else
            {
                throw new ArgumentException("the Weight must be gratter than or equal to zero.");
            }
        }
        //2
        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if(newWeight >= 0 && extraPackingWeight>=0)
            {
                Weight = newWeight + extraPackingWeight;

            }
            else
            {
                throw new ArgumentException("the Weight must be gratter than or equal to zero.");
            }
        }
    }
}
