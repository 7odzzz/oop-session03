using System;
using System.Collections.Generic;
using System.Text;

namespace Lec_3_Oop_Assigment
{
    internal class DeliveryAddress
    {

        #region Fields
        private bool isReserved = false; // each address object can be reserved by one shipment only
        #endregion


        #region Auto Prop

        public string? City { get; set; }
        public string? Street { get; set; }
        public int BuildingNumber { get; set; }

        #endregion

        #region ctor


        public DeliveryAddress()
        {
            City = null;
            Street = null;
            BuildingNumber = 0;
        }

        public DeliveryAddress(string? city, string? street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;

        }



        #endregion


        #region methods
        public string GetFullAddress()
        {
            return $"City: {City} -- Street: {Street} -- BuildingNumber: {BuildingNumber}";
        }

        public bool ReserveAddresss()
        {

            if (isReserved)
            {
                Console.WriteLine("Address Is Reserved");
                return false;
            }

            Console.WriteLine("Address Is Available");
            isReserved = true;
            return true;

        }

        #endregion
    }
}
