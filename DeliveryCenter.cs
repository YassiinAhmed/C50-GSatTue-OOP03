using System;
using System.Collections.Generic;
using System.Text;

namespace Session08Task
{
    #region 5 Class Relationships
    internal class DeliveryCenter
    {
        private Shipment[] shipments;
        public string CenterName { get; private set; }

        public Driver Driver { get; set; }


        public DeliveryCenter(string centerName, Driver driver)
        {
            CenterName = centerName;
            shipments = new Shipment[20];
            Driver = driver;
        }

        public bool AddShipment(Shipment s)
        {
            if (shipments == null)
                return false;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = s;
                    return true;
                }
            }
            return false;
        }

        public Shipment this[int index]
        {
            get
            {
                if (shipments == null)
                    return default;

                if (index < 0 || index >= shipments.Length)
                    return default;

                return shipments[index];
            }
            set
            {
                if (shipments == null)
                    return;

                if (index < 0 || index >= shipments.Length)
                    return;

                shipments[index] = value;
            }
        }

        public Shipment this[string code]
        {
            get
            {
                if (shipments == null)
                    return default;

                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i].TrackingCode == code)
                        return shipments[i];
                }
                return default;
            }
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode) || shipments == null)
            {
                return false;
            }
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;

                }

            }

            return false;
        }

        #region 6 Update DeliveryCenter
        //Modify PrintAllShipments() to loop through the array and simply call shipment.PrintShipment();
        //— no manual
        //type-checking.That single call resolving to a different method per object is dynamic binding
        public void PrintAllShipment()
        {
           if(shipments == null)
            {
                return;
            }
            Console.WriteLine("=======================================");
            Console.WriteLine($"Delivery Center : {CenterName}");
            Console.WriteLine("=======================================");
            foreach (Shipment s in shipments)
            {
                if(s != null)
                {
                s.PrintShipment();
                Console.WriteLine("---------------------------");
                } 
            }
        }

        #endregion






        //public void PrintAllShipments()
        //{
        //    if (shipments == null) { return; }
        //    for (int i = 0; i < shipments.Length; i++)
        //    {
        //        if (shipments[i] != null)
        //        {
        //            Console.WriteLine($"==== {shipments[i].GetType().Name}====");
        //            shipments[i].PrintShipment();
        //            Console.WriteLine();
        //            Console.WriteLine("----------------------------");
        //        }
        //    }
        //}
    }
    #endregion
}
