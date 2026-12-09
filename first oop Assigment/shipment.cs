using System;
using System.Collections.Generic;
using System.Text;

namespace first_oop_Assigment
{
    //Part 01
    /*
        Question 1:
            a:not cahnge because its a variablue type 
            b:not change because imutability 
     */
    /*
        question 2:
               a:use a public identefire with fields
     */
    //b:
    internal struct shipment
    {
        private string Description;
        private double weight;
        private decimal DeliveryFee;

        public string Descriptions { get; set; }

        public double weights { get; set; }

        public decimal DeliveryFees { get; set; }

    }
}
