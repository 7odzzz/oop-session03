using System;
using System.Collections.Generic;
using System.Text;

namespace Lec_3_Oop_Assigment.Shipments
{
    //CLASS-STRUCT-INTERFACE-ENUM
    internal class InterNationalShipment : Shipment
    {

        #region Fields

        private string? destinationCountry;
        private decimal customsFee;



        #endregion


        #region PROPERTIES

        public string? DestinationCountry

        {
            get { return destinationCountry; }

            set
            {

                if (string.IsNullOrWhiteSpace(value)) // Checks on null , empty , whiteSpace
                    return;

                destinationCountry = value;
            }
        }


        public decimal CustomsFee
        {
            get { return customsFee; }

            //mrinfuv
            set
            {
                if (customsFee < 0)
                    return;

                customsFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + CustomsFee; }
        }
        #endregion


        #region CTOR

        public InterNationalShipment()
        {
            
        }
        public InterNationalShipment(string? destinationCountry)
        {
            DestinationCountry = destinationCountry;

        }

        public InterNationalShipment(string? trackingCode, string? description
                , decimal weight, decimal deliveryFee, DeliveryAddress destination, string? destinationCountry, decimal customsFee)

                        : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        #endregion


        #region Methods

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
            Console.WriteLine("---------------------------------------------");

        }
        
        public virtual void GenerateCustomsReport ()
        {}


        #endregion




    } 
}

