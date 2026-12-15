using OOPSession02;

namespace OOPSession03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Part 01 — Theoretical Questions
            #region Q1
            //Q1 Overloading, Overriding, and Binding
            //    a) What is the difference between Method Overloading and Method Overriding?
            // Answer:
            // [Method overloading] (compile-time polymorphism) defines multiple methods in the same class with
            // the same name but different parameter lists (type, count, or order).
            // [Method overriding] (runtime polymorphism) redefines a virtual, abstract, or override method from
            // a parent class inside a child class using the same method signature (name and parameters). 

            //    b) What is the difference between Static Binding and Dynamic Binding?
            // Answer:
            // [Static binding / Early binding] (compile-time binding) occurs when the compiler determines which method
            // or member to call at compile time based on the declared type of the variable or expression.
            // [Dynamic binding / Late binding] (runtime binding) occurs when the method to be called is determined at runtime
            // based on the object's actual type.
            #endregion

            #region Q2
            //Q2 Sealed Classes and Methods
            //    a) What is the purpose of the sealed keyword when applied to a class?
            // Answer:
            // The sealed keyword prevents a class from being inherited. It is used to restrict further derivation of a class,
            // ensuring that no other class can extend it.This can be useful for security, performance, or design reasons.

            //    b) What is the difference between a sealed class and a sealed method?
            // Answer:
            // A sealed class cannot be inherited by any other class, whereas a sealed method (sealed override) is an overridden
            // method inside a derived class that cannot be overridden by subclasses further down the inheritance chain.

            //    c) Can a sealed method be overridden? Why? 
            // Answer:
            // Marking an overridden method with sealed override explicitly instructs the C# compiler
            // to close that method's virtual dispatch chain at the current class level. Any subclass that attempts to override
            // it again triggers a compile-time error (CS0239: cannot override inherited member because it is sealed).
            #endregion

            //Part 02 — Practical
            //10 Main() Checklist
            // a.Create a Driver.
            Driver driver = new Driver(1,"Ahmed","0103474");

            // b. Create a DeliveryCenter.
            DeliveryCenter deliveryCenter = new DeliveryCenter("Cairo Center");

            // c. Assign the Driver to the DeliveryCenter.
            deliveryCenter.Driver = driver;

            // d. Create one StandardShipment.
            DeliveryAddress address = new DeliveryAddress("Cairo", "Tahrir St", 42);
            Shipment standardShipment = new StandardShipment("TRK001", "Standard Shipment", 10.0, 5.0m, address);

            // e. Create one ExpressShipment
            DeliveryAddress expressAddress = new DeliveryAddress("Alexandria", "Corniche Rd", 15);
            Shipment expressShipment = new ExpressShipment("TRK-1002", "Urgent Documents", 1.5, 60M, expressAddress, 25M);

            // f. Create one InternationalShipment
            DeliveryAddress intlAddress = new DeliveryAddress("Berlin", "Unter den Linden", 77);
            Shipment internationalShipment = new InternationalShipment("Germany",150m, "TRK-1003", "Electronics", 4.0, 120, intlAddress);

            // g. Add all shipments to the DeliveryCenter.
            deliveryCenter.AddShipment(standardShipment);
            deliveryCenter.AddShipment(expressShipment);
            deliveryCenter.AddShipment(internationalShipment);
        }
    }
}
