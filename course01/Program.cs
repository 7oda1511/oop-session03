using System;

namespace SmartDeliveryManagementSystem
{
    #region Theoretical Notes - Polymorphism, Binding & Sealed Members
    /*
    Q1 (a) - Method Overloading vs. Method Overriding
    - Overloading: Same method name in a type with different parameter signatures
      (count, types, or order). Resolved at compile time; does not use virtual/override.
    - Overriding: Redefining a virtual/abstract base method in a derived class using
      'override' with the same signature. Resolved at runtime based on the actual object.

       (b) - Static Binding vs. Dynamic Binding
    - Static (Early) Binding: Call target is bound at compile time from the declared
      reference type (non-virtual methods, 'new' hiding, and overloads).
    - Dynamic (Late) Binding: Call target is resolved at runtime from the concrete
      object instance through 'virtual' and 'override'.

    Q2 (a) - 'sealed' on a Class
    - Prevents any other class from inheriting from it, closing further subclassing.

       (b) - Sealed Class vs. Sealed Method
    - A sealed class cannot be inherited at all.
    - A sealed method (marked 'sealed override') stops further overriding of that
      specific member in downstream derived classes while keeping the class inheritable.

       (c) - Can a sealed method be overridden? Why?
    - No. Sealing an override terminates the override chain for any further subclasses;
      overriding it again is disallowed by the compiler.
    */
    #endregion

    internal class Program
    {
        static void Main(string[] args)
        {
            #region Setup Driver & DeliveryCenter
            Driver driver = new Driver(101, "Ahmed Mohamed", "01000000000");
            DeliveryCenter center = new DeliveryCenter("Borg El Arab Hub");
            center.Driver = driver;
            #endregion

            #region Create & Add Shipments
            StandardShipment standard = new StandardShipment(
                "SH001", "Laptop", 3m, 80m,
                new DeliveryAddress("Alexandria", "El-Gaish St", "12"));

            ExpressShipment express = new ExpressShipment(
                "SH002", "Mobile Phone", 2m, 60m,
                new DeliveryAddress("Cairo", "Tahrir St", "5"), 30m);

            InternationalShipment international = new InternationalShipment(
                "SH003", "Television", 8m, 120m,
                new DeliveryAddress("Berlin", "Alexanderplatz", "9"), "Germany", 100m);

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);
            #endregion

            #region Print All Shipments (Dynamic Binding)
            center.PrintAllShipments();
            #endregion

            #region DeliveryHelper Demonstration
            Console.WriteLine("Printing Using DeliveryHelper...");
            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine("Standard Shipment Printed Successfully.\n");

            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine("Express Shipment Printed Successfully.\n");

            DeliveryHelper.PrintShipmentDetails(international);
            Console.WriteLine("International Shipment Printed Successfully.\n");
            #endregion

            #region Method Overloading Demonstration
            Console.WriteLine("Updating Weight...");
            Console.WriteLine($"Original Weight: {standard.Weight} KG");

            standard.UpdateWeight(5m);
            Console.WriteLine($"Updated Weight: {standard.Weight} KG");

            standard.UpdateWeight(5m, 0.5m);
            Console.WriteLine($"Updated Weight After Packing: {standard.Weight} KG\n");
            #endregion

            #region Mixed Shipment[] Loop
            Console.WriteLine("Printing Using Shipment []");
            Shipment[] shipments = { standard, express, international };
            foreach (Shipment s in shipments)
            {
                s.PrintShipment();
                Console.WriteLine();
            }
            #endregion

            #region Sealed Class & Sealed Method Demonstration
            CompletedShipment completed = new CompletedShipment(
                "SH004", "Books", 1m, 40m,
                new DeliveryAddress("Giza", "Haram St", "3"));
            completed.PrintShipment();
            Console.WriteLine();

            PriorityInternationalShipment priorityIntl = new PriorityInternationalShipment(
                "SH005", "Medical Kit", 4m, 150m,
                new DeliveryAddress("Munich", "Main St", "20"), "Germany", 80m);
            priorityIntl.GenerateCustomsReport();
            #endregion
        }
    }
}