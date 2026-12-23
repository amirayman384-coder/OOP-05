using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_05
{
    internal class DeliveryAddress
    {
        private string _city;
        private string _street;

        public string City
        {
            get => _city;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("City cannot be empty.");
                _city = value;
            }
        }

        public string Street
        {
            get => _street;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Street cannot be empty.");
                _street = value;
            }
        }

        public DeliveryAddress(string city, string street)
        {
            City = city;
            Street = street;
        }

        public override string ToString() => $"{Street}, {City}";
    }
}