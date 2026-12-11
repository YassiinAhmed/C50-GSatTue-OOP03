using System;
using System.Collections.Generic;
using System.Text;

namespace Session08Task
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment(string trackingcode, string descrip, double weightt, decimal deliveryFees, DeliveryAddress dest)
           : base(trackingcode, descrip, weightt, deliveryFees, dest)
        {

        }
        #region 3 Override EstimatedCost
        public override decimal EstimatedCost => base.EstimatedCost;

        #endregion

        #region 4 Override PrintShipment()

        public override void PrintShipment()
        {
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Weight: " + Weight + "KG");
            Console.WriteLine("Delivery Fee: " + DeliveryFee + "EGP");
            Console.WriteLine("Estimated Cost: " + EstimatedCost + "EGP");

        }

        #endregion
    }
}
