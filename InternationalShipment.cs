using System;

namespace ConsoleApp1;

public class InternationalShipment : Shipment
{
    public string DestinationCountry
    {
        get;
        set;
    }

    public double CustomsFee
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
        get { return deliveryFee + (weight * 5) + CustomsFee; }
    }
    public InternationalShipment(string DestinationCountry,
        double CustomFee,
        string trackingCode,
        string description,
        double weight,
        double deliveryFee,
        DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
    {   
        this.DestinationCountry = DestinationCountry;
        this.CustomsFee = CustomFee;

    }
}
