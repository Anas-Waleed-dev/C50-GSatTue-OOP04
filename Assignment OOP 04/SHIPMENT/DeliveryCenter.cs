using Assignment_OOP_04.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_04.SHIPMENT
{

    public class DeliveryCenter
    {
        private Shipment[] _shipments;

        public string CenterName { get; set; }

        // Driver
     //   public Driver Driver { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            _shipments = new Shipment[20];
        }

        
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < _shipments.Length)
                {
                    return _shipments[index];
                }

                return default;
            }

            set
            {
                if (index >= 0 && index < _shipments.Length)
                {
                    _shipments[index] = value;
                }
            }
        }

        
        public Shipment this[string trackingCode]
        {
            get
            {
                foreach (Shipment shipment in _shipments)
                {
                    if (shipment != null &&
                        shipment.TrackingCode == trackingCode)
                    {
                        return shipment;
                    }
                }

                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null &&
                    _shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < _shipments.Length - 1; j++)
                    {
                        _shipments[j] = _shipments[j + 1];
                    }

                    _shipments[_shipments.Length - 1] = null;

                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine($"Delivery Center: {CenterName}");

            bool found = false;

            foreach (Shipment shipment in _shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();
                    Console.WriteLine("----------------------");
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No shipments available.");
            }
        }

         
        public void PrintTrackingStatuses()
        {
            

            foreach (Shipment shipment in _shipments)
            {
                if (shipment != null)
                {
                    ITrackable trackable = shipment as ITrackable;

                    if (trackable != null)
                    {
                        Console.WriteLine(trackable.GetTrackingStatus());
                    }
                }
            }
        }

    }

}
