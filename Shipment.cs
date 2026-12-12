using System;
using System.Collections.Generic;
using System.Text;

namespace Session08Task
{
    #region Part02 : 1 Update the Shipment Class

    internal class Shipment
    {
        private string trackingCode;
        private string description;
        private double weight;
        private decimal deliveryFee;



        public string TrackingCode
        {
            get
            {
                return trackingCode;
            }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }
            }
        }

        public string Description
        {
            get
            {
                return description;
            }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;

                }
            }
        }
        public double Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;

                }

            }
        }

        #region 5 Class Relationships
        public DeliveryAddress Destination { get; set; }
        #endregion

        #region 3 Override EstimatedCost
        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + ((decimal)Weight * 5); }
        }

        #endregion




        public Shipment(string trackingcode)
        {
            trackingCode = trackingcode;
            description = "Unknown";
            weight = 1;
            deliveryFee = 50;
            Destination = default!;
        }



        public Shipment(string trackingcode, string descrip, double weightt,
         decimal deliveryFees, DeliveryAddress dest)
        {
            trackingCode = trackingcode;
            description = descrip;
            weight = weightt;
            deliveryFee = deliveryFees;
            Destination = dest;
        }




        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }


        #region 4 Override PrintShipment()
        public virtual void PrintShipment()
        {
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Weight: " + Weight);
            Console.WriteLine("Delivery Fee: " + DeliveryFee);
            Console.WriteLine("Destination: " + Destination.GetFullAddress());
            Console.WriteLine("Estimated Cost: " + EstimatedCost);
        }


        #endregion


        #region Method Overloading — add two versions of the weight-update method:
        //1. Updates the shipment weight.
        //2. Updates the shipment weight after adding the extra packing weight.

        public void UpdateWeight(double weightt)
        {
                Weight = weightt;
        }

        public void UpdateWeight(double weightt, double extraweight)
        {
            if (extraweight >= 0)
            Weight = weightt + extraweight;
        }

        #endregion

    }
    #endregion
}
