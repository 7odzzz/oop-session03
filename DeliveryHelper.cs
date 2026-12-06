using Lec_3_Oop_Assigment.Shipments;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lec_3_Oop_Assigment
{
    internal static class DeliveryHelper
    {
         public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment(); // this method is virtual so it's late binding and the last overriden for this method will run
        }
    }
}
