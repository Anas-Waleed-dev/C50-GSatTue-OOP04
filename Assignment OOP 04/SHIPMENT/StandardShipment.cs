using Assignment_OOP_04.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_04.SHIPMENT
{
    public class StandardShipment : Shipment , ITrackable, IInsurable
    {
       
            public StandardShipment(
                string trackingCode,
                string description,
                decimal weight,
                decimal deliveryFee,
                string city,
                string street,
                int buildingNumber)
                : base(trackingCode, description, weight, deliveryFee,
                       city, street, buildingNumber)
            {
            }

            public override decimal EstimatedCost
            {
                get
                {
                    return DeliveryFee + (Weight * 5);
                }
            }

            public override void PrintShipment()
            {
                Console.WriteLine("StandardShipment");

                Console.WriteLine($"Tracking Code : {TrackingCode}");
                Console.WriteLine($"Description   : {Description}");
                Console.WriteLine($"Weight        : {Weight} KG");
                Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
                Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
                Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            }
        //interfaces
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }
    }

