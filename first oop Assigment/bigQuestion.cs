using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace first_oop_Assigment
{
    public struct DeliveryAddress
    {
        public string city;
        public string street;
        public int buldingnumber;

        public DeliveryAddress(string city,string street,int buldingnumber)
        {
            this.city = city;
            this.street = street;
            this.buldingnumber = buldingnumber;
        }

        public string GetFullAdress()
        {
            return $"city {city} street {street} buldingnumber {buldingnumber}";
        }

    }
    public struct Shipment
    {
        private String trackingcode;
        private string description;
        private double weight;
        private decimal deliveryFee;

        public DeliveryAddress Destination;
         public string TrackingCode 
        {
            get { return trackingcode; }
            set
            {
                if(string.IsNullOrWhiteSpace(value))//ال value دي القيمه الجديده اللي المستخدم هيضيفها
                {
                    throw new ArgumentException("trackingcode canot be null or empty");
                }
                trackingcode = value;
            }
        }
         public string Description
        {
            get { return description; }
            set
            {
                if(string.IsNullOrWhiteSpace(value))//ال value دي القيمه الجديده اللي المستخدم هيضيفها
                {
                    throw new ArgumentException("Description canot be null or empty");
                }
                description = value;

            }
        }
        
        /// //////////////////////////////////////////////
     
         public double Weight
        {
            get { return weight; }
            set
            {
                if(value<=0)//ال value دي القيمه الجديده اللي المستخدم هيضيفها
                {
                    throw new ArgumentException("weight cannot be zero");
                }
                weight = value;
            }
        }
         public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if(value<=0)//ال value دي القيمه الجديده اللي المستخدم هيضيفها
                {
                    throw new ArgumentException("deliveryFee cannot be zero");
                }
                deliveryFee = value;
            }
        }

        public string TrackingCodes { get;  }

        public string Descriptions { get;
            set
            {
                if (string.IsNullOrWhiteSpace(value))//ال value دي القيمه الجديده اللي المستخدم هيضيفها
                {
                    throw new ArgumentException("Description canot be null or empty");
                }
                description = value;
            }
        }
        public double Weights { get;
            set
            {
                if (value <= 0)//ال value دي القيمه الجديده اللي المستخدم هيضيفها
                {
                    throw new ArgumentException("weight cannot be zero");
                }
                weight = value;
            }
        }

    public decimal DeliveryFees { get; set; }
    public decimal EstimatedCost {
            get
            {
                return deliveryFee + ((decimal)weight * 5);
            }
        }
    public DeliveryAddress Destinations { get; set; }
    public Shipment(string trackingcode)
        {
            this.trackingcode = trackingcode;
            description = "UnKnown";
            weight = 1;
            deliveryFee = 50;
        }
    public Shipment(string trackingcode,string description,double weight,decimal deliveryFee, DeliveryAddress destination)
        {
            this.trackingcode = trackingcode;
            this.description = description;
            this.weight = weight;
            this.deliveryFee = deliveryFee;
            this.Destination = destination;
        }

    public void UpdateDeliveryFee(decimal newFee)
        {
            if(newFee>0)
            {
                deliveryFee = newFee;
            }
        }
    public void PrintShipment()
        {
            Console.WriteLine(trackingcode);
            Console.WriteLine(description);
            Console.WriteLine(weight);
            Console.WriteLine(deliveryFee);
            Console.WriteLine(Destination.GetFullAdress());
            Console.WriteLine(EstimatedCost);

        }
    }
    public struct DeliveryCenter
    {
        private Shipment[] shipments;

        public DeliveryCenter()
        {
            shipments = new Shipment[10];
        }
        
    }
}
