using System;
using System.Collections.Generic;
using System.Text;

namespace Lec_3_Oop_Assigment
{
    internal class Driver
    {
        #region Prop
        public int DriverId { get; set; }
        public string? FullName { get; set; }
        public double PhoneNumber { get; set; }

        #endregion


        #region Ctor
        public Driver(int driverId, string? fullName, double phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        } 
        #endregion


    }
}
