using System;
using System.Collections.Generic;
using System.Text;

namespace Session08Task
{
    internal class InternationalShipment : Shipment
    {
        
        public string DestinationCountry
        {
            get => DestinationCountry;

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    DestinationCountry = value;
                }
            }

        }
        public decimal CustomsFee
        {
            get;

            set
            {
                if (CustomsFee >= 0)
                    CustomsFee = value;
            }


        }
        public InternationalShipment(string trackingcode, string descrip,
            double weightt, decimal deliveryFees, DeliveryAddress dest, string Destinationcountry
            , decimal CustomsFees) : base(trackingcode, descrip, weightt, deliveryFees, dest)
        {
            DestinationCountry = Destinationcountry;
            CustomsFee = CustomsFee;
        }

        public virtual string GenerateCustomsReport()
        {
            return $"Custom Fees Report: {CustomsFee}";
        }
        #region 3 Override EstimatedCost
        public override decimal EstimatedCost => (base.EstimatedCost) + CustomsFee;

        #endregion

        #region 4 Override PrintShipment()

        public override void PrintShipment()
        {
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Weight: " + Weight + "KG");
            Console.WriteLine("Delivery Fee: " + DeliveryFee + "EGP");
            Console.WriteLine("Destination Country: " + Destination);
            Console.WriteLine("Customs Fee: " + CustomsFee + "EGP");
            Console.WriteLine("Estimated Cost: " + EstimatedCost + "EGP");
        }

        #endregion
    }
}
