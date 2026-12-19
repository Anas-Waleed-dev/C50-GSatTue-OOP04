using Assignment_OOP_04.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_04.SHIPMENT
{

    public class InternationalShipment : Shipment, ITrackable, IInsurable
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
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }

        public InternationalShipment(string trackingCode,string description,decimal weight,
                                     decimal deliveryFee,string city,string street,
                                      int buildingNumber,string destinationCountry,decimal customsFee)
                                     : base(trackingCode, description, weight, deliveryFee,
                                            city, street, buildingNumber)
        {
           this.DestinationCountry = destinationCountry;
            this.CustomsFee = customsFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("InternationalShipment");

            Console.WriteLine($"Tracking Code      : {TrackingCode}");
            Console.WriteLine($"Description        : {Description}");
            Console.WriteLine($"Weight             : {Weight} KG");
            Console.WriteLine($"Delivery Fee       : {DeliveryFee} EGP");
            Console.WriteLine($"Destination        : {Destination.GetFullAddress()}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee        : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost     : {EstimatedCost} EGP");
        }

        
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Customs Report Generated.");
        }
        //interface
        public string GetTrackingStatus()
        {
            
                return $"Shipment {TrackingCode} has been Delivered.";
            

        }
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
    }

}
