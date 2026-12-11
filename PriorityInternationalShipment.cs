using System;
using System.Collections.Generic;
using System.Text;

namespace Session08Task
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingcode, string descrip,
            double weightt, decimal deliveryFees, DeliveryAddress dest, string Destinationcountry
            , decimal CustomsFees) : base(trackingcode, descrip, weightt, deliveryFees,
            dest,Destinationcountry, CustomsFees)
        {
            
        }

        public sealed override string GenerateCustomsReport()
        {
            return base.GenerateCustomsReport();
        }
        
    }
}
