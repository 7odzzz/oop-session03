using System;
using System.Collections.Generic;
using System.Text;

namespace Lec_3_Oop_Assigment.Shipments
{
    internal class StandardShipment : Shipment
    {
        #region Properties
        public override decimal EstimatedCost => base.EstimatedCost;
        #endregion


        #region CTOR


        public StandardShipment(string? trackingCode, string? description
               , decimal weight, decimal deliveryFee, DeliveryAddress destination)
                                                                                   : base(trackingCode, description, weight, deliveryFee, destination)
            {

            }



        #endregion

        #region Methods

        //public override string ToString()
        //{
        //    return $"Tracking Code: {TrackingCode} -- Description: {Description} -- Weight: {Weight} -- Delivery Fee: {DeliveryFee} -- Destination: {Destination.GetFullAddress()}";
        //}

       // Overriden from the base class {dynamic binding}
        public override void PrintShipment()
        {
            base.PrintShipment() ; // TC Desc  We Df EC

        } 
       
        
        #endregion
    }

}

