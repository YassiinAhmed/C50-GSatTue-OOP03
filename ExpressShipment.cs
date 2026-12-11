using System;
using System.Collections.Generic;
using System.Text;

namespace Session08Task
{
    internal class ExpressShipment : Shipment
    {
        public decimal ExtraFee
        {
            get => ExtraFee;

            set
            {
                if (ExtraFee >= 0)
                {
                    value = ExtraFee;
                }

            }

        }

        public ExpressShipment(string trackingcode, string descrip, double weightt,
            decimal deliveryFees, DeliveryAddress dest, decimal Extrafees) : base(trackingcode, descrip, weightt, deliveryFees, dest)
        {
            ExtraFee = Extrafees;
        }
        #region 3 Override EstimatedCost
        public override decimal EstimatedCost => (base.EstimatedCost) + ExtraFee;

        #endregion

        #region 4 Override PrintShipment()

        public override void PrintShipment()
        {
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Weight: " + Weight + "KG");
            Console.WriteLine("Delivery Fee: " + DeliveryFee + "EGP");
            Console.WriteLine("Extra Fee: " + ExtraFee + "EGP");
            Console.WriteLine("Estimated Cost: " + EstimatedCost + "EGP");
        }

        #endregion
    }
}
