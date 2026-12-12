using System.Numerics;

namespace Session08Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 — Theoretical Questions
            #region Q1 Overloading, Overriding, and Binding

            // a) What is the difference between Method Overloading and Method Overriding?
            // Answer:
            // Overloading: Same method name with different parameters in the same class.
            // Overriding: A derived(Child) class redefines a method inherited from the base class.

            //=========================================================================

            // b) What is the difference between Static Binding and Dynamic Binding?
            // Answer:
            // Static Binding: Method call is resolved at compile time based on reference(variable) type.
            // Dynamic Binding: Method call is resolved at runtime based on the actual object type.

            #endregion
            #region Q2 Sealed Classes and Methods

            // a) What is the purpose of the sealed keyword when applied to a class?
            //Prevents a class from being inherited by another class.

            //=========================================================================

            // b) What is the difference between a sealed class and a sealed method?
            // Answer:
            // Sealed class: Cannot be inherited.
            // Sealed method: Cannot be overridden by derived classes.

            //=========================================================================

            // c) Can a sealed method be overridden? Why?
            //No because a sealed method prevents overriding in derived classes.

            #endregion
            #endregion
            #region Part 02 - Practical
            #region 10 Main() Checklist
            // a. Create a Driver.

            Driver driver = new Driver(1, "Ahmed Mohamed", 1234);

            //b. Create a DeliveryCenter.
            //c. Assign the Driver to the DeliveryCenter.

            DeliveryCenter center = new DeliveryCenter("Cairo Center", driver);

            //d. Create one StandardShipment.

            DeliveryAddress deliveryAddress = new DeliveryAddress("Cairo", "Tahrir St", 16);

            StandardShipment standardShipment = new StandardShipment("SH001", "laptop", 3, 80, deliveryAddress);

            //e. Create one ExpressShipment.

            ExpressShipment expressShipment = new ExpressShipment("SH002", "Mobile Phone", 2, 60, deliveryAddress, 30);

            //f. Create one InternationalShipment.

            InternationalShipment internationalShipment = new InternationalShipment("SH003", "Television", 8,
            120, deliveryAddress, "Germany", 100);

            //g. Add all shipments to the DeliveryCenter.

            Shipment[] mixed = { standardShipment, expressShipment, internationalShipment };
            foreach (Shipment s in mixed)
            {
                center.AddShipment(s);
            }

            //h. Print all shipments using PrintAllShipments().

            center.PrintAllShipment();

            //i. Call DeliveryHelper.PrintShipmentDetails() for each shipment.

            foreach (Shipment s in mixed)
            {
                DeliveryHelper.PrintShipmentDetails(s);

            }
            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using DeliveryHelper...");
            Console.WriteLine("Standard Shipment Printed Successfully.");
            Console.WriteLine("Express Shipment Printed Successfully.");
            Console.WriteLine("International Shipment Printed Successfully.");
            Console.WriteLine("==========================================");

            //j. Demonstrate both versions of UpdateWeight().

            Console.WriteLine("Updating Weight...");
            Console.WriteLine($" Original Weight : {standardShipment.Weight} KG");
            standardShipment.UpdateWeight(2);
            Console.WriteLine($" Updated Weight : {standardShipment.Weight} KG");
            standardShipment.UpdateWeight(5, 0.5);
            Console.WriteLine($" Updated Weight After Packing : {standardShipment.Weight} KG");
            Console.WriteLine("==========================================");

            //k. Build a Shipment[] holding mixed types and print all of them in a loop.

            Console.WriteLine();
            Console.WriteLine("Printing Using Shipment[]...");
            foreach (Shipment s in mixed)
            {
                s.PrintShipment();
            }
            Console.WriteLine();
            Console.WriteLine("Standard Shipment...");
            Console.WriteLine("Express Shipment...");
            Console.WriteLine("International Shipment...");
            Console.WriteLine("==========================================");

            //L. Demonstrate the sealed class and sealed method (comments or code).

            // Sealed Method:-

            // PriorityInternationalShipment declares GenerateCustomsReport() as sealed override,
            // So any class that inherits from it cannot override this method again.

            // Code:-
            // -----------------------------------------------------------------------------------
            // internal class AnotherShipment : PriorityInternationalShipment
            // {
            //     public override string GenerateCustomsReport() {
            //
            //     }
            // }
            // ---------------------------------------------------------------------------------

            // Sealed Class:-

            // If PriorityInternationalShipment itself were declared sealed class,
            // So no class would inherit from it at all.

            // Code:-
            // ---------------------------------------------------------------------------------
            // internal class AnotherShipment : PriorityInternationalShipment {
            //  
            // }    
            // ---------------------------------------------------------------------------------
            #endregion
            #endregion
        }
    }
}
