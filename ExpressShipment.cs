using System;

namespace ConsoleApp1;

public class ExpressShipment : Shipment
{
    public double ExtraFee
    {
        get;
        set
        {
            if (value >= 0)
                field = value;

        }

    }
    override public double EstimatedCost
    {
        get { return deliveryFee + (weight * 5) + ExtraFee; }
    }

    public ExpressShipment(string trackingCode,
        string description,
        double weight,
        double deliveryFee,
        DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
    {
        
    }

}
