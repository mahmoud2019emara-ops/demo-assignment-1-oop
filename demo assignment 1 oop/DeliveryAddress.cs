using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace demo_assignment_1_oop
{
     struct DeliveryAddress
    {
       public string city;
       public string street;
        public int buildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            this.city = city;
            this.street = street;
            this.buildingNumber = buildingNumber;
        }
        
        public string GetFullAddress()
        {
            return $"{city}, {street} {buildingNumber}";
        }
        
        
                        
    }
}
