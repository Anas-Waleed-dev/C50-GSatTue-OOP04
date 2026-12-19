using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_04.SHIPMENT
{
    public struct DeliveryAddress
    {

        private string _city;
        private string _street;
        private int _buildingNumber;

        public string City
        {
            get => _city;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _city = value;
            }
        }

        public string Street
        {
            get => _street;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _street = value;
            }
        }

        public int BuildingNumber
        {
            get => _buildingNumber;
            set
            {
                if (value > 0)
                    _buildingNumber = value;
            }
        }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            _city = "";
            _street = "";
            _buildingNumber = 0;

            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{City}, {Street}, Building No. {BuildingNumber}";
        }
    }
}
