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
        }
    }
}
