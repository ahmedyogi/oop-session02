using System;
using System.Security.Cryptography;
using System.Text;
using ConsoleApp1;



internal class Program
{
    static void Main(string[] args)
    {
        #region PART 1
        /*
            question 1
            a)
             the class is ref type, the struct is value type
             the class can inhert from other classes, the struct can't
             the class is made for complex logic,the struct is made for simple data types

             b)
             because it's stored in the heap so it doesn't fill the stack with complex logic


             question 2
             a)shipment
             b)ExpressShipment
             c)TrackingCode
             d)because it's more readable,reasonable,doesn't conflict DRY






        */

        #endregion

        // part2

        DeliveryCenter d1 = new DeliveryCenter();
        DeliveryAddress s1DeliveryAddress = new DeliveryAddress();
        DeliveryAddress s2DeliveryAddress = new DeliveryAddress();
        DeliveryAddress s3DeliveryAddress = new DeliveryAddress();
        Console.WriteLine("Enter Delivery Center Name:");
        d1.CenterName = Console.ReadLine();

        #region shipment 1

        Console.WriteLine("Enter shipment 1 tracking code:");
        string trackingCode1 = Console.ReadLine();


        Console.WriteLine("Enter shipment 1 description:");
        string description1 = Console.ReadLine();



        Console.WriteLine("Enter shipment 1 weight:");
        double weight1 = double.Parse(Console.ReadLine());


        Console.WriteLine("Enter shipment 1 delivery Fee:");
        double deliveryFee1 = double.Parse(Console.ReadLine());

        Console.WriteLine("Enter shipment 1 building number:");

        s1DeliveryAddress.BuildingNumber = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter shipment 1 street:");
        s1DeliveryAddress.Street = Console.ReadLine();

        Console.WriteLine("Enter shipment 1 city:");
        s1DeliveryAddress.City = Console.ReadLine();

        StandardShipment standardShipment = new StandardShipment(trackingCode1, description1, weight1, deliveryFee1, s1DeliveryAddress);
        #endregion


        #region shipment 2

        Console.WriteLine("Enter shipment 2 tracking code:");
        string trackingCode2 = Console.ReadLine();


        Console.WriteLine("Enter shipment 2 description:");
        string description2 = Console.ReadLine();



        Console.WriteLine("Enter shipment 2 weight:");
        double weight2 = double.Parse(Console.ReadLine());


        Console.WriteLine("Enter shipment 2 delivery Fee:");
        double deliveryFee2 = double.Parse(Console.ReadLine());

        Console.WriteLine("Enter shipment 2 building number:");

        s2DeliveryAddress.BuildingNumber = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter shipment 2 street:");
        s2DeliveryAddress.Street = Console.ReadLine();

        Console.WriteLine("Enter shipment 2 city:");
        s2DeliveryAddress.City = Console.ReadLine();

        ExpressShipment expressShipment = new ExpressShipment(trackingCode2, description2, weight2, deliveryFee2, s2DeliveryAddress);
        #endregion


        #region shipment 3


        string destinationCountry;

        Console.WriteLine("Enter shipment 3 destination country:");
        do
        {
            destinationCountry = Console.ReadLine();

        } while (string.IsNullOrWhiteSpace(destinationCountry));

        Console.WriteLine("Enter shipment 3 Custom Fee:");
        double CustomFee = double.Parse(Console.ReadLine());


        Console.WriteLine("Enter shipment 3 tracking code:");
        string trackingCode3 = Console.ReadLine();


        Console.WriteLine("Enter shipment 3 description:");
        string description3 = Console.ReadLine();



        Console.WriteLine("Enter shipment 3 weight:");
        double weight3 = double.Parse(Console.ReadLine());


        Console.WriteLine("Enter shipment 3 delivery Fee:");
        double deliveryFee3 = double.Parse(Console.ReadLine());

        Console.WriteLine("Enter shipment 3 building number:");

        s3DeliveryAddress.BuildingNumber = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter shipment 3 street:");
        s3DeliveryAddress.Street = Console.ReadLine();

        Console.WriteLine("Enter shipment 3 city:");
        s3DeliveryAddress.City = Console.ReadLine();

        InternationalShipment InternationalShipment = new InternationalShipment(destinationCountry,
        CustomFee,
         trackingCode3,
          description3,
            weight3,
           deliveryFee3,
            s3DeliveryAddress);


        #endregion

        d1.AddShipment(standardShipment);
        d1.AddShipment(expressShipment);
        d1.AddShipment(InternationalShipment);

        d1.PrintAllShipments();


    }


}