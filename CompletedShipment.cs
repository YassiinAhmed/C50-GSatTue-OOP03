using System;
using System.Collections.Generic;
using System.Text;

namespace Session08Task
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingcode, string descrip,
            double weightt, decimal deliveryFees, DeliveryAddress dest, string Destinationcountry
            , decimal CustomsFees) : base(trackingcode, descrip, weightt, deliveryFees, dest)
        {
            
        }
    }
}
