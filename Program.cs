namespace OOP_05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             * Assignment 05 - Smart Delivery Management System
             *
             * ================= Part 01 : Theoretical Questions =================
             *
             * Q1 Object Copying
             * a) What happens when you assign one object variable to another?
             *   Only the reference (the address) is copied. Both variables point to
             *   the same object in memory.
             * b) Does assigning one object to another create a new object?
             *   No. No new object is created, so a change made through one variable
             *   is seen through the other.
             * c) Copying an object vs copying its reference?
             *   Copying the reference gives two variables for ONE object.
             *   Copying the object creates a NEW object with its own memory.
             *
             * Q2 Shallow Copy vs Deep Copy
             * a) What is a Shallow Copy?
             *   A new object whose fields are copied one by one (MemberwiseClone()).
             * b) What is a Deep Copy?
             *   A new object where the referenced objects are copied too.
             * c) Reference-type members in a Shallow Copy?
             *   Only the reference is copied, so the original and the copy share
             *   the same inner object.
             * d) Reference-type members in a Deep Copy?
             *   New inner objects are created, so the copy is fully independent.
             * e) When is Deep Copy safer?
             *   When the copy will be modified and the original must not change,
             *   e.g. copying a shipment and changing its address.
             *
             * Q3 Static Members
             * a) Static field vs instance field?
             *   A static field belongs to the class and has ONE copy shared by all
             *   objects. An instance field belongs to each object.
             * b) Static method? Can it access instance members directly?
             *   A method called on the class, not on an object. It can't access
             *   instance members directly because there is no 'this'.
             * c) Static constructor? When is it executed?
             *   It initializes static members. It has no modifiers or parameters, is
             *   called automatically (never manually) once, before the first object
             *   is created or the first static member is accessed.
             * d) Static class? Can you create an object from it?
             *   A class with only static members. No, it can't be instantiated
             *   or inherited.
             *
             * Q4 Extension Methods
             * a) What is an Extension Method?
             *   A static method that adds a new method to an existing type without
             *   changing or inheriting from it.
             * b) Which keyword is used in the first parameter?
             *   'this'.
             * c) Where must it be declared?
             *   Inside a non-generic, non-nested static class.
             * d) Can it access private members?
             *   No. It only sees the public (and internal) members of the type.
             *
             * Q5 Partial Classes and Partial Methods
             * a) What is a Partial Class?
             *   A class split into several files using the 'partial' keyword. The
             *   compiler merges them into one class.
             * b) Why split a class into multiple files?
             *   To organize big classes by responsibility, let several developers
             *   work at once, and separate generated code from written code.
             * c) What is a Partial Method?
             *   A method declared in one part of a partial class and optionally
             *   implemented in another part (partial void Name();).
             * d) What if a declared partial method has no implementation?
             *   The compiler removes the method and all calls to it. No error.
             */

            // ================= Part 02 : Practical =================

            DeliveryUtilities.PrintSystemTitle();

            // 5) Static Constructor: reading a static member of Shipment makes the
            //    CLR run the static constructor automatically (no manual call).
            _ = Shipment.TotalShipmentsCreated;
            Console.WriteLine();

            // Creating Shipments
            DeliveryUtilities.PrintSystemTitle("Creating Shipments...");
            Console.WriteLine();

            StandardShipment standard = new StandardShipment(
                "SH001", "Laptop", 3, 80, "Cairo", "Tahrir St");
            Console.WriteLine("Standard Shipment Created");

            ExpressShipment express = new ExpressShipment(
                "SH002", "Mobile Phone", 2, 60, "Giza", "Haram St", 30);
            Console.WriteLine("Express Shipment Created");

            InternationalShipment international = new InternationalShipment(
                "SH003", "Television", 8, 120, "Berlin", "Main St", "Germany", 100);
            Console.WriteLine("International Shipment Created");

            DeliveryCenter center = new DeliveryCenter();
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // 6) Static Method: called on the class, no object needed
            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();

            // 1) Object Copying
            DeliveryUtilities.PrintSystemTitle("Object Copying");
            Console.WriteLine();

            Shipment shipment1 = standard;
            Shipment shipment2 = shipment1;   // reference assignment: no new object
            Console.WriteLine($"Original Shipment  : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment  : {shipment2.TrackingCode}");
            Console.WriteLine();
            Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, shipment2)}");

            Shipment actualCopy = shipment1.CopyShipment();   // a real copy: new object
            Console.WriteLine($"Same Object (after CopyShipment) : {ReferenceEquals(shipment1, actualCopy)}");
            Console.WriteLine();

            // 2) Shallow Copy
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine("Shallow Copy");
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine();

            Shipment shallow = standard.ShallowCopy();
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallow.Destination.City}");
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            shallow.Destination.City = "Giza";
            Console.WriteLine();
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallow.Destination.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(standard.Destination, shallow.Destination)}");
            Console.WriteLine();

            standard.Destination.City = "Cairo";   // reset before the deep copy demo

            // 3) Deep Copy
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine("Deep Copy");
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine();

            Shipment deep = standard.DeepCopy();
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deep.Destination.City}");
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            deep.Destination.City = "Giza";
            Console.WriteLine();
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deep.Destination.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(standard.Destination, deep.Destination)}");
            Console.WriteLine();

            // 8) Extension Methods
            DeliveryUtilities.PrintSystemTitle("Extension Methods");
            Console.WriteLine();

            Shipment[] all = { standard, express, international };
            foreach (Shipment s in all)
                Console.WriteLine(s.GetSummary());

            Console.WriteLine();
            Console.WriteLine($"{standard.TrackingCode} Is Delivered : {standard.IsDelivered()}");
            Console.WriteLine($"{international.TrackingCode} Is Delivered : {international.IsDelivered()}");
            Console.WriteLine();

            // Tracking Status (partial method is called from UpdateTrackingStatus)
            DeliveryUtilities.PrintSystemTitle("Tracking Status");
            Console.WriteLine();
            express.UpdateTrackingStatus("Out For Delivery");
            Console.WriteLine();

            // 7) Static Utilities
            DeliveryUtilities.PrintSystemTitle("Static Utilities");
            Console.WriteLine();
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine("Delivery Center");
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();

            // 10) Partial Method
            DeliveryUtilities.PrintSystemTitle("Partial Method");
            Console.WriteLine();
            international.UpdateTrackingStatus("Delivered");
            Console.WriteLine();

            // Assignment 04 functionality still works
            DeliveryUtilities.PrintSystemTitle("Assignment 04 Features");
            Console.WriteLine();
            center.PrintAllShipments();

            Console.WriteLine();
            DeliveryUtilities.PrintSystemTitle("Tracking Status (ITrackable)");
            Console.WriteLine();
            center.PrintTrackingStatuses();

            Console.WriteLine();
            DeliveryUtilities.PrintSystemTitle("Insurance (IInsurable)");
            Console.WriteLine();
            IInsurable[] insurables = { standard, express, international };
            foreach (IInsurable item in insurables)
                DeliveryReport.PrintInsurance(item);

            Console.WriteLine();
            DeliveryUtilities.PrintSystemTitle("Assignment Completed");
        }
    }
}