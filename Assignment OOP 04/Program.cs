using Assignment_OOP_04.SHIPMENT;

namespace Assignment_OOP_04
{
    internal class Program
    {
        static string ReadString(string massage)
        {
            string value;
            while (true)
            {
                Console.Write(massage);
                value = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value;
                }
                Console.WriteLine("Invalid Input Try Again.");

            }
        }
        static decimal ReadDecimal(string massage)
        {
            decimal value;
            while (true)
            {
                Console.Write(massage);
                if (decimal.TryParse(Console.ReadLine(), out value) && value >= 0)
                {

                    return value;

                }
                Console.WriteLine("Invalid Input. Try Again.");


            }
        }
        static int ReadInt(string massage)
        {
            int value;

            while (true)
            {
                Console.Write(massage);

                if (int.TryParse(Console.ReadLine(), out value) && value > 0)
                {
                    return value;
                }

                Console.WriteLine("Invalid Input. Try Again.");
            }
        }
        static void Main(string[] args)
        {
            #region Part 01 — Theoretical Questions

            #region Question 1 Abstraction
            //a) What is Abstraction in Object-Oriented Programming?
            //-------------Answer------------
            /*
             * Abstraction is consept of the oop , it is the process of hiding the implementation details and showing only the essential features of an object to the user.
             */
            //b) Why is abstraction considered one of the four pillars of OOP?
            //---------------Answer----------
            /*
             * b)  abstraction considered one of the four pillars of OOP because it reduces complexity by hiding unnecessary details and improves code maintainbility ,and Enhances security and promotes reusability.
             */
            #endregion
            #region Question 2 Abstract Classes vs. Interfaces
            //a) What is the difference between an Abstract Class and an Interface?
            //--------------------Answer-----------------
            /*
             * Abstract : can have abstract and concerte method , can have fields and property and inheritance and have constructor and that cannot be instantiated directly.
             * interface : can have abstract method and default method cannot have fields and constructor and class can implement multiple interfaces, and used to specify common capabilities that can be implemented by different classes .
             */

            //b) When would you choose an Interface instead of an Abstract Class?
            //-------------------Answer-------------------
            /*
             * An Interface is preferred when different or unrelated classes need to implement the same functionality without sharing a common base class andwhen you are buliding a plugin based or scalable system and you want toachieve loose coupling.
             */

            //c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            //-------------------Answer--------------------
            /*
             * No, it does not support multiple class inheritance A class can inherit from only one abstract or concrete class,  and a class can implement multiple interfaces at the same time.
             */


            #endregion
            #region Part 02 — Practical
            DeliveryCenter center = new DeliveryCenter(" Delivery Center");
            Console.WriteLine("=============================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("=============================================");
            // Standard Shipment
            Console.WriteLine("\n--- Standard Shipment ---");

            string trackingCode1 = ReadString("Enter Tracking Code: ");
            string description1 = ReadString("Enter Description: ");
            decimal weight1 = ReadDecimal("Enter Weight: ");
            decimal deliveryFee1 = ReadDecimal("Enter Delivery Fee: ");

            string city1 = ReadString("Enter City: ");
            string street1 = ReadString("Enter Street: ");
            int buildingNumber1 = ReadInt("Enter Building Number: ");

            StandardShipment standard = new StandardShipment(trackingCode1,description1,weight1,
                                                             deliveryFee1,city1,street1,buildingNumber1);

            center.AddShipment(standard);
            Console.WriteLine("\n----------------------------------------------------");
            // Express Shipment
            Console.WriteLine("\n Express Shipment \n");

            string trackingCode2 = ReadString("Enter Tracking Code: ");
            string description2 = ReadString("Enter Description: ");
            decimal weight2 = ReadDecimal("Enter Weight: ");
            decimal deliveryFee2 = ReadDecimal("Enter Delivery Fee: ");

            string city2 = ReadString("Enter City: ");
            string street2 = ReadString("Enter Street: ");
            int buildingNumber2 = ReadInt("Enter Building Number: ");

            decimal extraFee = ReadDecimal("Enter Extra Fee: ");

            ExpressShipment express = new ExpressShipment(trackingCode2,description2,weight2,
                                                           deliveryFee2,city2,street2,buildingNumber2,extraFee);

            center.AddShipment(express);
            Console.WriteLine("\n----------------------------------------------------");

            // International Shipment
            Console.WriteLine("\n International Shipment \n");

            string trackingCode3 = ReadString("Enter Tracking Code: ");
            string description3 = ReadString("Enter Description: ");
            decimal weight3 = ReadDecimal("Enter Weight: ");
            decimal deliveryFee3 = ReadDecimal("Enter Delivery Fee: ");

            string city3 = ReadString("Enter City: ");
            string street3 = ReadString("Enter Street: ");
            int buildingNumber3 = ReadInt("Enter Building Number: ");

            string destinationCountry = ReadString("Enter Destination Country: ");
            decimal customsFee = ReadDecimal("Enter Customs Fee: ");

            InternationalShipment international = new InternationalShipment(trackingCode3,description3,weight3,deliveryFee3,
                                                                            city3,street3,buildingNumber3,destinationCountry,customsFee);

            center.AddShipment(international);

            // Tracking Status
            Console.WriteLine("====================================");
            Console.WriteLine("\nTracking Statuses\n");
           
            center.PrintTrackingStatuses();

            // Insurance 
            DeliveryReport report = new DeliveryReport();

            Console.WriteLine("\n====================================");
            Console.WriteLine("\nInsurance \n");
           
            report.PrintInsurance(standard);
            report.PrintInsurance(express);
            report.PrintInsurance(international);
            Console.WriteLine("\n====================================\n");


            Console.WriteLine("\nInterface Polymorphism Demonstrated Successfully.");
            #endregion
            #endregion
        }
    }
}
