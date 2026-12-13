/*

 Part1:

Q1  Object Copying
a) When you assign one object variable to another, only the reference (the address)
   is copied. Both variables then point to the same object in memory.
b) No. Assignment does not create a new object. There is still only one object,
   and two variables refer to it.
c) Copying an object creates a new, separate object in memory with the same data.
   Copying a reference creates another pointer to the same object, so a change made
   through one variable is visible through the other.

Q2  Shallow Copy vs Deep Copy
a) A Shallow Copy creates a new object and copies its fields. Value-type fields are
   copied by value, but reference-type fields only have their reference copied.
b) A Deep Copy creates a new object and also creates new copies of the objects it
   references, so the copy is completely independent from the original.
c) In a Shallow Copy, the reference-type members of the original and the copy point
   to the same object, so they are shared.
d) In a Deep Copy, the reference-type members are copied into new objects, so the
   original and the copy each have their own separate object.
e) A Shipment that holds a DeliveryAddress: if the address of a copied shipment is
   changed, the original shipment must not change. A Deep Copy keeps them independent.

Q3  Static Members
a) A static field belongs to the class itself, not to any object. There is one copy
   shared by all objects. An instance field belongs to each object, and each object
   has its own copy.
b) A static method belongs to the class and is called using the class name, without
   creating an object. It cannot directly access instance members, because it has no
   current object (no this). It can only reach them through an object reference.
c) A static constructor initializes the static members of a class. It has no access
   modifier and no parameters, it cannot be called manually, and it runs automatically
   once, before the first object is created or any static member is used.
d) A static class contains only static members. It cannot be instantiated, so no
   object can be created from it, and it cannot be inherited.

Q4  Extension Methods
a) An extension method adds a new method to an existing type without changing its
   source code or inheriting from it. It is called as if it were an instance method.
b) The this keyword, placed before the first parameter (for example: this Shipment shipment).
c) In a static class (non-generic and not nested), as a static method.
d) No. It can only access the public (and internal) members of the class it extends,
   like any outside code.

Q5  Partial Classes and Partial Methods
a) A partial class is a class whose definition is split into several parts, using the
   partial keyword. The compiler combines all parts into one single class.
b) To organize a large class by responsibility, to let several developers work on
   different files, and to keep generated code separate from hand-written code.
c) A partial method is declared in one part of a partial class (with the partial
   keyword, returning void) and can optionally be implemented in another part.
d) If a declared partial method has no implementation, the compiler removes the method
   and every call to it. There is no error and no cost at run time.
*/

//Part2:


internal class Program
{
    static void Main(string[] args)
    {
        DeliveryUtilities.PrintSystemTitle();
        Console.WriteLine();

       
        Shipment.GetTotalShipmentsCreated();
        Console.WriteLine();

        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Creating Shipments...");
        DeliveryUtilities.PrintSeparator();
        Console.WriteLine();

        StandardShipment standard = new StandardShipment(
            "SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir Street", 15));
        Console.WriteLine("Standard Shipment Created");

        ExpressShipment express = new ExpressShipment(
            "SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Cairo", "Nasr Street", 20), 30);
        Console.WriteLine("Express Shipment Created");

        InternationalShipment international = new InternationalShipment(
            "SH003", "Television", 8, 120, new DeliveryAddress("Cairo", "Salah Salem Street", 5), "Germany", 100);
        Console.WriteLine("International Shipment Created");

        Console.WriteLine();
        Console.WriteLine("Total Shipments Created : " + Shipment.GetTotalShipmentsCreated());
        Console.WriteLine();

       
        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Object Copying");
        DeliveryUtilities.PrintSeparator();
        Console.WriteLine();

        Shipment shipment1 = standard;
        Shipment shipment2 = shipment1;

        Console.WriteLine("Original Shipment  : " + shipment1.TrackingCode);
        Console.WriteLine("Assigned Shipment  : " + shipment2.TrackingCode);
        Console.WriteLine();
        Console.WriteLine("Same Object : " + ReferenceEquals(shipment1, shipment2));

        Shipment actualCopy = shipment1.CopyShipment();
        Console.WriteLine("Same Object After CopyShipment() : " + ReferenceEquals(shipment1, actualCopy));
        Console.WriteLine();

        DeliveryUtilities.PrintSeparator('-');
        Console.WriteLine("Shallow Copy");
        DeliveryUtilities.PrintSeparator('-');
        Console.WriteLine();

        Shipment shallow = standard.ShallowCopy();

        Console.WriteLine("Original Shipment Address : " + standard.Destination.City);
        Console.WriteLine("Copied Shipment Address   : " + shallow.Destination.City);
        Console.WriteLine();
        Console.WriteLine("Changing copied shipment address...");
        shallow.Destination.City = "Giza";
        Console.WriteLine();
        Console.WriteLine("Original Shipment Address : " + standard.Destination.City);
        Console.WriteLine("Copied Shipment Address   : " + shallow.Destination.City);
        Console.WriteLine();
        Console.WriteLine("Same DeliveryAddress Object : " + ReferenceEquals(standard.Destination, shallow.Destination));
        Console.WriteLine();

        DeliveryUtilities.PrintSeparator('-');
        Console.WriteLine("Deep Copy");
        DeliveryUtilities.PrintSeparator('-');
        Console.WriteLine();

        Shipment deep = express.DeepCopy();

        Console.WriteLine("Original Shipment Address : " + express.Destination.City);
        Console.WriteLine("Copied Shipment Address   : " + deep.Destination.City);
        Console.WriteLine();
        Console.WriteLine("Changing copied shipment address...");
        deep.Destination.City = "Giza";
        Console.WriteLine();
        Console.WriteLine("Original Shipment Address : " + express.Destination.City);
        Console.WriteLine("Copied Shipment Address   : " + deep.Destination.City);
        Console.WriteLine();
        Console.WriteLine("Same DeliveryAddress Object : " + ReferenceEquals(express.Destination, deep.Destination));
        Console.WriteLine();

        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Extension Methods");
        DeliveryUtilities.PrintSeparator();
        Console.WriteLine();

        Console.WriteLine(standard.GetSummary());
        Console.WriteLine(express.GetSummary());
        Console.WriteLine(international.GetSummary());
        Console.WriteLine();
        Console.WriteLine("SH001 Is Delivered : " + standard.IsDelivered());
        Console.WriteLine("SH003 Is Delivered : " + international.IsDelivered());
        Console.WriteLine();

        
        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Tracking Status");
        DeliveryUtilities.PrintSeparator();
        Console.WriteLine();

        standard.UpdateTrackingStatus("Out For Delivery");
        Console.WriteLine();

      
        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Static Utilities");
        DeliveryUtilities.PrintSeparator();
        Console.WriteLine();

        DeliveryUtilities.PrintSeparator('-');
        Console.WriteLine("Delivery Center");
        DeliveryUtilities.PrintSeparator('-');
        Console.WriteLine();
        Console.WriteLine("Total Shipments Created : " + Shipment.GetTotalShipmentsCreated());
        Console.WriteLine();

        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Partial Method");
        DeliveryUtilities.PrintSeparator();
        Console.WriteLine();

        standard.UpdateTrackingStatus("Delivered");
        Console.WriteLine();

        DeliveryUtilities.PrintSeparator();
        Console.WriteLine("Assignment Completed");
        DeliveryUtilities.PrintSeparator();
    }
}
