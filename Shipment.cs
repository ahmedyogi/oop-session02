using System;

namespace ConsoleApp1;

public class Shipment
{
    protected string trackingCode;
    protected string description;
    protected double weight;
    protected double deliveryFee;

    public DeliveryAddress Destination { get; set; }

    public string TrackingCode
    {
        get { return trackingCode; }
        private set { if (!string.IsNullOrWhiteSpace(value)) trackingCode = value; }
    }

    public string Description
    {
        get { return description; }
        set { if (!string.IsNullOrWhiteSpace(value)) description = value; }
    }

    public double Weight
    {
        get { return weight; }
        set { if (value > 0) weight = value; }
    }

    public double DeliveryFee
    {
        get { return deliveryFee; }
        private set { if (value > 0) deliveryFee = value; }
    }

    virtual public double EstimatedCost
    {
        get { return deliveryFee + (weight * 5); }
    }

    public Shipment(string trackingCode)
    {
        this.trackingCode = "";
        description = "";
        weight = 1;
        deliveryFee = 1;
        Destination = new DeliveryAddress();

        TrackingCode = trackingCode;
    }

    public Shipment(string trackingCode, string description, double weight, double deliveryFee, DeliveryAddress destination)
    {
        this.trackingCode = "";
        this.description = "";
        this.weight = 1;
        this.deliveryFee = 1;
        Destination = destination;

        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
    }

    public void UpdateDeliveryFee(double newFee)
    {
        DeliveryFee = newFee;
    }

    public void PrintShipment()
    {
        Console.WriteLine($"tracking code: {trackingCode}, description: {description}, weight: {weight}, deliveryFee: {deliveryFee}, estimated cost: {EstimatedCost}, destination: {Destination}");
    }
}