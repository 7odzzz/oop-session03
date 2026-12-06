using Lec_3_Oop_Assigment.Shipments;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lec_3_Oop_Assigment
{
    internal class DeliveryCenter
    {


        #region Fields
        private string? CenterName { get; set; }
        private Shipment[] shipments = new Shipment[5]; // initialized here so every ctor is safe
        #endregion



        #region Prop
        public Driver Driver { get; set; }


        #endregion



        #region CTOR

        public DeliveryCenter()
        {

        }
        public DeliveryCenter(string? centerName, Driver driver) // every center name has his own shipments
        {

            CenterName = centerName;
            Driver = driver;

        }


        #endregion





        #region Indexers
        public Shipment this[int index] // EX: Shipment shipment = shipment[5]; 
        {
            get
            {
                //return shipments[index];
                if (index < 0 || index >= shipments.Length || shipments[index] is null)
                    return null!;
                return shipments[index];
            }

            set
            {
                if (index < 0 || index >= shipments.Length)
                    return;
                shipments[index] = value;

            }


        }


        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                        return shipments[i];

                }
                Console.WriteLine("No Matching TrackingCode ");
                return null!;
            }
        }

        #endregion



        #region Methods
        public bool AddShipment(Shipment shipment)
        {


            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }

            }
            return false; //center is full

        }


        public bool RemoveShipment(string trackingCode)
        {


            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null!; // restore to defaults , empty the slot

                    Console.WriteLine("Shipment Removed Successfully! ");
                    return true;
                }


            }
            return false; //shipment not found
        }

        public void PrintAllShipments()
        {

            Console.WriteLine("------------------------------------------");

            bool isEmpty = true;

            foreach (Shipment s in shipments)
            {
                if (s is null)
                    continue; // skip empty slots

                s.PrintShipment(); // actual object will run
                Console.WriteLine("------------------------------------------");
                isEmpty = false;
            }

            if (isEmpty)
                Console.WriteLine("No shipments in this center.");
        }


        #endregion
    }

}
