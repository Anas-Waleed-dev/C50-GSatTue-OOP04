using Assignment_OOP_04.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_04.SHIPMENT
{
    public class ExpressShipment : Shipment, ITrackable,IInsurable
    {
       
            private decimal _extraFee;

            public decimal ExtraFee
            {
                get
                {
                    return _extraFee;
                }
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
                get
                {
                    return DeliveryFee + (Weight * 5) + ExtraFee;
                }
            }

            public ExpressShipment(string trackingCode,string description,decimal weight,
                                  decimal deliveryFee,string city,string street,
                                 int buildingNumber,decimal extraFee)
                : base(trackingCode, description, weight, deliveryFee,
                       city, street, buildingNumber)
            {
                this.ExtraFee = extraFee;
            }

            public override void PrintShipment()
            {
                Console.WriteLine("ExpressShipment");

                Console.WriteLine($"Tracking Code : {TrackingCode}");
                Console.WriteLine($"Description   : {Description}");
                Console.WriteLine($"Weight        : {Weight} KG");
                Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
                Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
                Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
                Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            }
        //interfaces
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is out of Delivery. ";
        }
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
        }

    }

